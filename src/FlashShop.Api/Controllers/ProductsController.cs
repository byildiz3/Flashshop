using FlashShop.Application.Common.Messaging;
using FlashShop.Application.Products;
using FlashShop.Application.Products.GetProductById;
using FlashShop.Application.Products.GetProducts;
using FlashShop.Application.Products.UpdateProductPrice;
using Microsoft.AspNetCore.Mvc; 

namespace FlashShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IDispatcher dispatcher) : ControllerBase
    {
        public sealed record UpdatePriceRequest(decimal NewPrice);

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,CancellationToken cancellationToken=default)
        {
            
            var result = await dispatcher.Send(new GetProductsQuery(categoryId, page, pageSize),cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id,CancellationToken cancellationToken)
        {
            var product = await dispatcher.Send(new GetProductByIdQuery(id), cancellationToken);
            return product is null ? NotFound() : Ok(product);

        }
        [HttpPut("{id:int}/price")]
        public async Task<IActionResult> UpdatePrice(int id,UpdatePriceRequest body,CancellationToken cancellationToken)
        {
            var updated = await dispatcher.Send(new UpdateProductPriceCommand(id, body.NewPrice), cancellationToken);
            return updated ? NoContent() : NotFound();
        }

    }
}
