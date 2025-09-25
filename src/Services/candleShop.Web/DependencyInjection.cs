using CandleShop.Catalog.Infrastructure.Extensions;
using CandleShop.Catalog.Presentation.Extensions;
using CandleShop.Framework.Presentation;
using CandleShop.Framework.Presentation.Extensions;
using Scalar.AspNetCore;

namespace candleShop.Web
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddOpenApi();
            services.AddCatalogPresentation();
            services.AddCatalogInfrastructure(configuration);
            //for app.UseExceptionHandler
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            // services.AddEndpoints(AssemblyRefrence.Assembly);
            return services;
        }

        public static WebApplication UseMiddleware(this WebApplication app)
        {
            app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                app.MapGet("/", () => Results.Redirect("/scalar")).WithTags("Root");
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.MapEndPoints();
            return app;
        }
    }
}
