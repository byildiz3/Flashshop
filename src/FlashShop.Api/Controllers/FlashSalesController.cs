using FlashShop.Api.Contracts.FlashSales;
using FlashShop.Api.Extensions;
using FlashShop.Api.RateLimiting;
using FlashShop.Application.FlashSales;
using FlashShop.Application.FlashSales.Purchase;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlashShop.Api.Controllers
{
    [Route("api/flash-sales")]
    [ApiController]
    public class FlashSalesController(ISender sender) : ApiBaseController
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateFlashSaleRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateFlashSaleCommand(request.ProductId, request.SalePrice, request.Quantity, request.StartsAt, request.EndsAt);

            var result = await sender.Send(command, cancellationToken);
            if (result.IsSuccess)
                return Created($"/api/flash-sales/{result.Value}", new { id = result.Value });

            return Problem(result.Error);
        }

        [Authorize]
        [RedisRateLimit("flash-purchase", limit: 5, windowSeconds: 10)]
        [HttpPost("{saleId:int}/purchase")]
        public async Task<IActionResult> Purchase(int saleId, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new PurchaseSaleCommand(saleId, User.GetUserId()!.Value), cancellationToken);

            if (result.IsSuccess)
            {
                var body = new { orderId = result.Value!.OrderId };
                return result.Value.IsNew ? Created($"api/orders/{result.Value}", new { orderId = result.Value }) : Ok(body);
            }


            return Problem(result.Error);
        }
    }
}
