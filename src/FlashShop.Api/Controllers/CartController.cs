using FlashShop.Api.Api;
using FlashShop.Api.Extensions;
using FlashShop.Application.Carts;
using FlashShop.Application.Carts.GetCard;
using FlashShop.Application.Carts.IncrementCartItem;
using FlashShop.Application.Carts.RemoveCartItem;
using FlashShop.Application.Carts.SetCartItemQuantity;
using FlashShop.Domain.Carts;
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
        

        [HttpGet]
        public async Task<ActionResult<CartDto>> Get([FromHeader(Name = ApiHeaders.GuestCartId)] Guid? guestCardId,CancellationToken cancellationToken)
        {
            var cartId = ResolveCartId(guestCardId);

            if (cartId == null)
                return CartIdMissing();

            return Ok(await sender.Send(new GetCardQuery(cartId), cancellationToken));
        }

        [HttpPut("items/{productId:int}")]
        public async Task<IActionResult> SetQuantity([FromHeader(Name = ApiHeaders.GuestCartId)] Guid? guestCardId, int productId,SetCartItemQuantityRequest body,CancellationToken cancellationToken)
        {
            var cartId = ResolveCartId(guestCardId);

            if (cartId == null)
                return CartIdMissing();

            var found = await sender.Send(new SetCartItemQuantityCommand(cartId, productId, body.Quantity), cancellationToken);
            return found ? NoContent() : NotFound();
        }

        [HttpDelete("items/{productId:int}")]
        public async Task<IActionResult> RemoveItem([FromHeader(Name= ApiHeaders.GuestCartId)] Guid? guestCardId, int productId,CancellationToken cancellationToken)
        {
            var cartId = ResolveCartId(guestCardId);

            if (cartId == null)
                return CartIdMissing();

            await sender.Send(new RemoveCartItemCommand(cartId,productId),cancellationToken);
            return NoContent();
        }

        [HttpPost("items/{productId:int}/increment")]
        public async Task<IActionResult> Increment([FromHeader(Name = ApiHeaders.GuestCartId)] Guid? guestCardId,int productId,CancellationToken cancellationToken)
        {
            var cartId = ResolveCartId(guestCardId);

            if (cartId == null)
                return CartIdMissing();

            var found = await sender.Send(new IncrementCartItemCommand(cartId, productId), cancellationToken);
            return found ? NoContent(): NotFound();
        }

        public sealed record SetCartItemQuantityRequest(int Quantity);


        private CartId? ResolveCartId(Guid? guestCartId)
        {
            var userId = User.GetUserId();

            if (userId != null)
                return CartId.ForUser(userId.Value);

            if (guestCartId != null)
                return CartId.ForGuest(guestCartId.Value);

            return null;
        }

        private ObjectResult CartIdMissing() => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Sepet kimliği bulunamadı",
                detail: $"Giriş yap ya da '{ApiHeaders.GuestCartId}' header'ı gönder"
            );
    }
}
