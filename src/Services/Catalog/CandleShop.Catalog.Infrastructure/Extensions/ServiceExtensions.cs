using CandleShop.Catalog.Domain.Product;
using CandleShop.Catalog.Infrastructure.Data;
using CandleShop.Catalog.Infrastructure.Products;
using CandleShop.Framework.Application.Contract;
using CandleShop.Framework.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace CandleShop.Catalog.Infrastructure.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            var assembly = typeof(ServiceExtensions).Assembly;
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<INotification, EmailServices>();
            services.AddScoped<IIdGenerator<Guid>, GuidGenerator>();

            services.AddDbContextPool<CatalogContext>(builder =>
            builder.UseSqlServer(configuration.GetConnectionString("CatalogDb"))
            );
            return services;
        }
    }
}
