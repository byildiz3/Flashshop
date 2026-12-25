using Microsoft.AspNetCore.Diagnostics;

namespace FlashShop.Api.ExceptionHandling
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                logger.LogInformation("İstek istemci tarafından iptal edildi: {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
                httpContext.Response.StatusCode = 499;
                return true;
            }

            logger.LogError(exception, "Beklenmeyen bir hata: {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Beklenmeyen bir hata oluştu",
                    Detail = "İsteğiniz işlenirken bir hata oluştu. Lütfen daha sonra tekrar deneyiniz. Sorun devam ederse traceId ile destek ekibine başvurun."
                }
            });
        }
    }
}
