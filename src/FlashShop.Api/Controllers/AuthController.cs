using FlashShop.Api.Api;
using FlashShop.Api.Extensions;
using FlashShop.Api.RateLimiting;
using FlashShop.Application.Users.GetCurrentUser;
using FlashShop.Application.Users.Login;
using FlashShop.Application.Users.RefreshToken;
using FlashShop.Application.Users.Register;
using FlashShop.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace FlashShop.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(ISender sender) : ApiBaseController
    {
        public sealed record RefreshRequest(string RefreshToken);
        [HttpPost]
        [Route("refresh")]
        public async Task<IActionResult> Refresh(RefreshRequest body, CancellationToken cancellationToken)
        {
            var tokens = await sender.Send(new RefreshTokenCommand(body.RefreshToken), cancellationToken);

            return tokens is null
                ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Oturum geçersiz veya süresi dolmuş") : Ok(tokens);
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register(RegisterRequest body, CancellationToken cancellationToken)
        {
            var userId = await sender.Send(new RegisterUserCommand(body.Email, body.Password));
            return StatusCode(StatusCodes.Status201Created, new { userId });
        }


        [HttpPost]
        [Route("login")]
        [RedisRateLimit("login",limit:5,windowSeconds:120)]
        public async Task<IActionResult> Login(LoginRequest body, [FromHeader(Name = ApiHeaders.GuestCartId)] Guid? guestCartId,CancellationToken cancellationToken)
        {
            var token = await sender.Send(new LoginCommand(body.Email, body.Password,guestCartId), cancellationToken);
            return token is null ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "E-posta veya şifre hatalı") : Ok(token);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var user = await sender.Send(new GetCurrentUserQuery(userId.Value), cancellationToken);
            return user == null ? NotFound() : Ok(user);
        }

        public sealed record LoginRequest(string Email, string Password);

    }
}
