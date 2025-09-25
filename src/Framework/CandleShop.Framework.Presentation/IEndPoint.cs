using Microsoft.AspNetCore.Routing;

namespace CandleShop.Framework.Presentation
{
    public interface IEndPoint
    {
        void MapEndPoint(IEndpointRouteBuilder builder);
    }
}
