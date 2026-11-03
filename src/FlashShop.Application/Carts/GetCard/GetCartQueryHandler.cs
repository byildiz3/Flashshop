using FlashShop.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.GetCard
{
    internal sealed class GetCartQueryHandler(ICartRepository carts, IAppDbContext db) : IRequestHandler<GetCardQuery, CartDto>
    {
        public async Task<CartDto> Handle(GetCardQuery request, CancellationToken cancellationToken)
        {
            var items = await carts.GetItemAsync(request.CartId);
            if (items.Count == 0)
                return CartDto.Empty;

            var productIds = items.Keys.ToList();

            var products = await db.Products.AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new { p.Id, p.Name, p.Price })
                .ToListAsync();

            var lines = products.Select(p => new CartItemDto(p.Id, p.Name, p.Price, items[p.Id], p.Price * items[p.Id]))
                .OrderBy(line => line.Name)
                .ToList();

            return new CartDto(lines, lines.Sum(l => l.Quantity), lines.Sum(l => l.lineTotal));
        }
    }
}
