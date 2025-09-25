using CandleShop.Catalog.Application.Product.Contract.DTOs;
using CandleShop.Framework.Domain;

namespace CandleShop.Catalog.Application.Product.Contract
{
    public interface IProductManager
    {
        Task<Result<Guid>> CreateProductAsync(CreateProductDTO dto);
    }
}