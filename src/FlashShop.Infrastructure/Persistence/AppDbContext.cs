using Bogus;
using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Catalog;
using FlashShop.Domain.FlashSales;
using FlashShop.Domain.Invoices;
using FlashShop.Domain.Notifications;
using FlashShop.Domain.Orders;
using FlashShop.Domain.Users;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FlashShop.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
    {
        public DbSet<Product> Products => Set<Product>();

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<User> Users => Set<User>();
        public DbSet<FlashSale> FlashSales => Set<FlashSale>();
        public DbSet<Order> Orders => Set<Order>();

        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<EmailLog> EmailLogs => Set<EmailLog>();

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken) =>
            Database.BeginTransactionAsync(cancellationToken);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(100).IsRequired();
                e.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Product>(e =>
            {
                e.Property(p => p.Name).HasMaxLength(200).IsRequired();
                e.Property(p => p.Description).HasMaxLength(1000);
                e.Property(p => p.Price).HasPrecision(18, 2);
            });
            
            modelBuilder.Entity<User>(e =>
            {
                e.Property(p => p.Email).HasMaxLength(256).IsRequired();
                e.HasIndex(p => p.Email).IsUnique();
                e.Property(p => p.PasswordHash).IsRequired();
            });
            
            modelBuilder.Entity<FlashSale>(e =>
            {
                e.Property(s => s.SalePrice).HasPrecision(18, 2);
                e.HasOne<Product>().WithMany().HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_FlashSales_SoldQuantity", "\"SoldQuantity\" >= 0 AND \"SoldQuantity\" <= \"TotalQuantity\""));
            });

            modelBuilder.Entity<Order>(b =>
            {
                b.Property(o => o.TotalAmount).HasPrecision(18, 2);
                
                b.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);                

                b.HasIndex(o => new { o.FlashSaleId, o.UserId })
                .IsUnique()
                .HasFilter("\"FlashSaleId\" Is NOT NULL");

                b.HasOne<User>().WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
                
                b.HasOne<FlashSale>().WithMany().HasForeignKey(o => o.FlashSaleId).OnDelete(DeleteBehavior.Restrict);
                
                b.OwnsMany(o => o.Items, items =>
                {
                    items.ToTable("OrderItems");
                    items.Property(i => i.UnitPrice).HasPrecision(18, 2);
                    items.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
                });
               
                b.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
            });
            modelBuilder.Entity<Invoice>(b =>
            {
                b.Property(i => i.Amount).HasPrecision(18, 2);
                b.Property(i => i.InvoiceNumber).HasMaxLength(20);
                b.HasIndex(i => i.OrderId).IsUnique();
                b.HasIndex(i => i.InvoiceNumber).IsUnique();
                b.HasOne<Order>().WithMany().HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<EmailLog>(b =>
            {
                b.Property(e => e.Template).HasMaxLength(50);
                b.Property(e => e.Recipient).HasMaxLength(256);
                b.HasIndex(e => new { e.OrderId, e.Template }).IsUnique();
                b.HasOne<Order>().WithMany().HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();
            base.OnModelCreating(modelBuilder);
        }
    }

    public static class DataSeeder
    {
        private const int ProductCount = 100_000;
        private const int BatchSize = 5_000;

        public static async Task SeedAsync(AppDbContext db,ILogger logger)
        {
            if (await db.Categories.AnyAsync()) return;

            var sw = Stopwatch.StartNew();

            string[] names = ["Elektronik", "Bilgisayar", "Telefon", "Ev & Yaşam", "Mutfak", "Spor", "Kitap", "Oyuncak", "Kozmetik", "Moda"];

            var categories = names.Select(n=> new Category { Name = n }).ToList();
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();

            var categoryIds=categories.Select(c=>c.Id).ToArray();

            Randomizer.Seed = new Random(42);

            var faker = new Faker<Product>("tr")
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
                .RuleFor(p => p.Price, f => Math.Round(f.Random.Decimal(50, 50_000), 2))
                .RuleFor(p => p.Stock, f => f.Random.Int(0, 500))
                .RuleFor(p => p.CreatedAt, f => f.Date.Past(2).ToUniversalTime())
                .RuleFor(p => p.CategoryId, f => f.PickRandom(categoryIds));

            db.ChangeTracker.AutoDetectChangesEnabled = false;

            for (int i = 0; i < ProductCount; i += BatchSize)
            {
                db.Products.AddRange(faker.Generate(BatchSize));
                await db.SaveChangesAsync();
                db.ChangeTracker.Clear();
                logger.LogInformation("Seed: {Count}/{Total}", i + BatchSize, ProductCount);
            }

            db.ChangeTracker.AutoDetectChangesEnabled = true;
            logger.LogInformation("Seed tamamlandı: {Elapsed} ms", sw.ElapsedMilliseconds);
        }
    }
}
