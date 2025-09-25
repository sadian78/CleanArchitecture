using CandleShop.Catalog.Application.Product;
using CandleShop.Catalog.Application.Product.Contract;
using CandleShop.Framework.Presentation.Extensions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CandleShop.Catalog.Presentation.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddCatalogPresentation(this IServiceCollection services)
        {
            var assembly = typeof(ServiceExtensions).Assembly;
            services.AddValidatorsFromAssembly(assembly);
            services.AddEndpoints(assembly);
            services.AddScoped<IProductManager, ProductManager>();
            return services;
        }
    }
}
