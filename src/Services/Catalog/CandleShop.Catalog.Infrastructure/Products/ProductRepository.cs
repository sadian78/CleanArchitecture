using CandleShop.Catalog.Domain.Product;
using CandleShop.Catalog.Infrastructure.Data;
using CandleShop.Framework.Presentation.Data;

namespace CandleShop.Catalog.Infrastructure.Products
{
    public class ProductRepository(CatalogContext context) : SqlRepository<Product, Guid>(context), IProductRepository
    {

    }
}
