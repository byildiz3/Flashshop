using FlashShop.Api.Extensions;
using FlashShop.Application.Users.GetCurrentUser;
using FlashShop.Application.Users.Login;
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
    public class AuthController(ISender sender,IConfiguration configuration) : ControllerBase
    {
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register(RegisterRequest body, CancellationToken cancellationToken)
        {
            var userId = await sender.Send(new RegisterUserCommand(body.Email, body.Password));
            return StatusCode(StatusCodes.Status201Created, new { userId });
        }


        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginRequest body,CancellationToken cancellationToken)
        {
           var aa= configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();
            var token = await sender.Send(new LoginCommand(body.Email, body.Password), cancellationToken);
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
