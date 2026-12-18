using FlashShop.Contracts.Diognostics;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlashShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public sealed class DevController(IBus bus, IWebHostEnvironment environment) : ControllerBase
    {
        [HttpPost("slow-work")]
        public async Task<IActionResult> PublishSlowWork(CancellationToken cancellationToken, int count = 100,  [FromQuery] int? ttlSeconds = null)
        {
            if (!environment.IsDevelopment())
                return NotFound();

            var requestedAt = DateTimeOffset.UtcNow;
            for (int i = 0; i <= count; i++) 
            {
                await bus.Publish(new SlowWorkRequested(i, count, requestedAt),
                    context =>
                    {
                        if(ttlSeconds is not null)
                            context.TimeToLive = TimeSpan.FromSeconds(ttlSeconds.Value);
                    },cancellationToken);
            }
            return Accepted(new { published = count, requestedAt });
        }
    }
}
