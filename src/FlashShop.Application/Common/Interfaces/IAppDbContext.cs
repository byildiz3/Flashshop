using FlashShop.Domain.Catalog;
using FlashShop.Domain.FlashSales;
using FlashShop.Domain.Orders;
using FlashShop.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Product> Products { get; }
        DbSet<Category>  Categories{ get; }
        DbSet<User> Users{ get; }
        DbSet<FlashSale> FlashSales{ get; }
        DbSet<Order> Orders{ get; }
        Task<int> SaveChangesAsync(CancellationToken cancellation = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    }
}
