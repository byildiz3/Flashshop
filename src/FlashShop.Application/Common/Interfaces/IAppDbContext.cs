using FlashShop.Domain.Catalog;
using FlashShop.Domain.Users;
using Microsoft.EntityFrameworkCore;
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
        Task<int> SaveChangesAsync(CancellationToken cancellation = default);

    }
}
