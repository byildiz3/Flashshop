using FlashShop.Application.Carts;
using FlashShop.Application.Carts.GetCard;
using FlashShop.Application.Carts.IncrementCartItem;
using FlashShop.Application.Carts.RemoveCartItem;
using FlashShop.Application.Carts.SetCartItemQuantity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FlashShop.Api.Controllers
{
    [Route("api/cart")]
    [ApiController]
    public class CartController(ISender sender) : ControllerBase
    {
        private const string CartIdHeader = "X-Cart-Id";

        [HttpGet]
        public async Task<ActionResult<CartDto>> Get([FromHeader(Name = CartIdHeader),BindRequired] Guid cartId,CancellationToken cancellationToken)
        {
            return Ok(await sender.Send(new GetCardQuery(cartId), cancellationToken));
        }

        [HttpPut("items/{productId:int}")]
        public async Task<IActionResult> SetQuantity([FromHeader(Name =CartIdHeader),BindRequired] Guid cartId,int productId,SetCartItemQuantityRequest body,CancellationToken cancellationToken)
        {
            var found = await sender.Send(new SetCartItemQuantityCommand(cartId, productId, body.Quantity), cancellationToken);
            return found ? NoContent() : NotFound();
        }

        [HttpDelete("items/{productId:int}")]
        public async Task<IActionResult> RemoveItem([FromHeader(Name=CartIdHeader),BindRequired] Guid cartId,int productId,CancellationToken cancellationToken)
        {
            await sender.Send(new RemoveCartItemCommand(cartId,productId),cancellationToken);
            return NoContent();
        }

        [HttpPost("items/{productId:int}/increment")]
        public async Task<IActionResult> Increment([FromHeader(Name = CartIdHeader),BindRequired] Guid cartId,int productId,CancellationToken cancellationToken)
        {
            var found = await sender.Send(new IncrementCartItemCommand(cartId, productId), cancellationToken);
            return found ? NoContent(): NotFound();
        }

        public sealed record SetCartItemQuantityRequest(int Quantity);
    }
}
