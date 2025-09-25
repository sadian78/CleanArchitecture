using CandleShop.Framework.Domain;

namespace CandleShop.Catalog.Domain.Product
{
    public class Product : Entity<Guid>
    {
        public Product(Guid productId) : base(productId)
        {

        }

        public string Name { get; private set; }
        public string? Description { get; set; }

        public static Result<Product> Create(Guid productId, string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Result.Failure<Product>(Error.Validation("Product:Create", "name is a required"));
            }
            var product = new Product(productId)
            {
                Name = name,
                Description = description
            };
            return Result.Success<Product>(product);
        }
    }
}