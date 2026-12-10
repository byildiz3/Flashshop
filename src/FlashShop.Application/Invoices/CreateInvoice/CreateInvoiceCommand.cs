using FlashShop.Application.Common.Messaging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Invoices.CreateInvoice
{
    public sealed record CreateInvoiceCommand(int OrderId, decimal Amount) : ICommand<Unit>;
}
