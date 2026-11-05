using System.Security.Claims;

namespace FlashShop.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? GetUserId(this ClaimsPrincipal user) => int.TryParse(user.FindFirstValue("sub"), out var id) ? id : null;
    }
}
