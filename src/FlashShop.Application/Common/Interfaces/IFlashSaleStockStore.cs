using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface IFlashSaleStockStore
    {
        Task InitilizeAsync(int saleId, int quantity, TimeSpan timeToLive);
        Task<ReservationStatus> TryReserveAsync(int saleId, int userId);
        Task ReleaseAsync(int saleId, int userId);
        Task<int?> SyncStockAsync(int saleId, int remaining, TimeSpan timeToLive);
    }
}
