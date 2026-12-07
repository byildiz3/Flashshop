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
    public class FlashSalesController(ISender sender) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateFlashSaleRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateFlashSaleCommand(request.ProductId, request.SalePrice, request.Quantity, request.StartsAt, request.EndsAt);

            var result = await sender.Send(command, cancellationToken);
            if (result.IsSuccess)
                return Created($"/api/flash-sales/{result.Value}", new { id = result.Value });

            return result.Error!.Code switch
            {
                "Products.NotFound" => Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Message),
                _ => Problem(statusCode: StatusCodes.Status400BadRequest, title: result.Error.Message),
            };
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


            var statusCode = result.Error!.Code switch
            {
                "FlashSale.NotFound" => StatusCodes.Status404NotFound,
                "FlashSale.NotActive" => StatusCodes.Status400BadRequest,
                "FlashSale.SoldOut" => StatusCodes.Status409Conflict,
                "FlashSale.OrderProcessing" => StatusCodes.Status409Conflict,
                "FlashSale.Unavailable" => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status400BadRequest
            };
            return Problem(statusCode: statusCode, title: result.Error.Message);
        }
    }
}
