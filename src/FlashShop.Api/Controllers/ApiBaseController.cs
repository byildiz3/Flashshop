using FlashShop.Application.Common.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlashShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiBaseController : ControllerBase
    {  
        protected ObjectResult Problem(Error error)
        {
            var (statusCode, title) = error.Type switch
            {
                ErrorType.NotFound => (StatusCodes.Status400BadRequest, "Kayıt bulunamadı"),
                ErrorType.Conflict => (StatusCodes.Status409Conflict, "Çakışma"),
                ErrorType.BusinessRule => (StatusCodes.Status400BadRequest, "İş kuralı ihlali"),
                ErrorType.Unavailable => (StatusCodes.Status503ServiceUnavailable, "Hizmet geçici olarak kullanılamıyor"),
                _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu"),     
            };

            var problemDetails = ProblemDetailsFactory.CreateProblemDetails(HttpContext, statusCode: statusCode, title: title, detail: error.Message);
            problemDetails.Extensions["errorCode"] = error.Code;

            if (error.Type == ErrorType.Unavailable)
                Response.Headers.RetryAfter = "5";

            return new ObjectResult(problemDetails) { StatusCode= statusCode };
        }
    }
}
