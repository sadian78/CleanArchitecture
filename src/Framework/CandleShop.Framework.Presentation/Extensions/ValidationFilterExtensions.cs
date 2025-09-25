using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace CandleShop.Framework.Presentation.Extensions
{
    public static class ValidationFilterExtensions
    {
        public static RouteHandlerBuilder Validate<TRequest>(this RouteHandlerBuilder builder)
        {
            builder.AddEndpointFilter<EndPointValidationFilter<TRequest>>();
            return builder;
        }
    }
}
