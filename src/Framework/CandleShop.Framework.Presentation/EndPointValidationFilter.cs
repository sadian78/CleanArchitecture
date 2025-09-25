using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace CandleShop.Framework.Presentation
{
    public class EndPointValidationFilter<TRequest>(IValidator<TRequest> validator) : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context,
            EndpointFilterDelegate next)
        {
            var request = context.Arguments.FirstOrDefault(argument => argument is TRequest);
            if (request is not null)
            {
                var validationResult = await validator.ValidateAsync((TRequest)request);
                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
            }
            return await next.Invoke(context);
        }
    }
}
