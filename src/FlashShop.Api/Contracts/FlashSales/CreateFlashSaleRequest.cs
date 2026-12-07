namespace FlashShop.Api.Contracts.FlashSales
{
    public sealed record CreateFlashSaleRequest(int ProductId, decimal SalePrice, int Quantity, DateTimeOffset StartsAt, DateTimeOffset EndsAt);
}
