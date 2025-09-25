using CandleShop.Catalog.Application.Product.Contract;
using CandleShop.Catalog.Application.Product.Contract.DTOs;
using CandleShop.Catalog.Domain.Product;
using CandleShop.Framework.Application.Contract;
using CandleShop.Framework.Domain;
using System.Reflection.Emit;

namespace CandleShop.Catalog.Application.Product
{
    public class ProductManager(IProductRepository productRepository, INotification notification, IIdGenerator<Guid> idGenerator) : IProductManager
    {
        public async Task<Result<Guid>> CreateProductAsync(CreateProductDTO dto)
        {
            //Senario for example create product, send email ,check has product 
            var productId = idGenerator.Next();
            var product = CandleShop.Catalog.Domain.Product.Product.Create(productId, dto.Name, dto.Description);
            if (product.IsFailar)
            {
                return Result.Failure<Guid>(product.Error);
            }
            await productRepository.InsertAsync(product.Value);
            await notification.SendAsync("", "");
            return productId;
        }
    }
}