using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.FlashSales.Reconcile
{
    public sealed record ReconcileFlashSaleStocksCommand : ICommand<int>;
}
