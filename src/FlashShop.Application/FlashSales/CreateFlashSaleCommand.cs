using FlashShop.Application.Common.Messaging;
using FlashShop.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.FlashSales
{
    public sealed record CreateFlashSaleCommand(int ProductId, decimal SalePrice, int Quantity, DateTimeOffset StartsAt, DateTimeOffset EndsAt) : ICommand<Result<int>>;
}
