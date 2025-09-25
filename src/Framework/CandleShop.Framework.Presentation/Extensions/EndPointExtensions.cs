using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace CandleShop.Framework.Presentation.Extensions
{
    public static class EndPointExtensions
    {
        public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
        {
            var endpoints = assembly.GetTypes()
                .Where(t => t.IsClass && t.IsAssignableTo(typeof(IEndPoint))).
                Select(endpointType => ServiceDescriptor.Transient(typeof(IEndPoint), endpointType));
            services.TryAddEnumerable(endpoints);
            return services;
        }
        public static WebApplication MapEndPoints(this WebApplication app)
        {
            var endpoints = app.Services.GetServices<IEndPoint>();
            foreach (var endpoint in endpoints)
            {
                endpoint.MapEndPoint(app);
            }
            return app;
        }
    }
}
