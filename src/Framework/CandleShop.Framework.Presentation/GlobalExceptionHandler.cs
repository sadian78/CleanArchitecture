using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CandleShop.Framework.Presentation
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, exception.Message);
            var problemDetail = new ProblemDetails()
            {
                Detail = exception.Message,
                Status = httpContext.Response.StatusCode,
                Title = "Error",
                Type = httpContext.Response.ContentType
            };
            return true;
        }
    }
}
