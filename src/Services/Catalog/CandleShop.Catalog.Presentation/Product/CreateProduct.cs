using CandleShop.Catalog.Application.Product.Contract;
using CandleShop.Catalog.Application.Product.Contract.DTOs;
using CandleShop.Framework.Presentation;
using CandleShop.Framework.Presentation.Extensions;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CandleShop.Catalog.Presentation.Product
{
    public class CreateProduct
    {
        //? Request
        public record CreateProductRequest(string Name, string Description);

        //? Validator(Data Annotation(old validation,Fluent, library Fluent Validation))

        //Single Responsibility
        public class ProductValidator : AbstractValidator<CreateProductRequest>
        {
            public ProductValidator()
            {
                RuleFor(m => m.Name).NotEmpty().WithMessage("نام اجباریست.")
                    .MinimumLength(3).WithMessage("حداقل طول مجاز سه حرف است.")
                    .MaximumLength(25);

                RuleFor(m => m.Name).NotEmpty().WithMessage("نام اجباریست.")
                    .MinimumLength(3).WithMessage("حداقل طول مجاز سه حرف است.")
                    .MaximumLength(25);

            }
        }


        //? Response
        public record CreateProductResponse(Guid productId);

        //? Endpoint
        public class CreateProductEndPoint : IEndPoint
        {
            public void MapEndPoint(IEndpointRouteBuilder builder)
            {
                builder.MapPost("/Products", CreateProductHandler)
                    .Validate<CreateProductRequest>()
                    .WithTags(EndPointSchema.ProductTag);
            }
        }

        //? Handler
        public static async Task<IResult> CreateProductHandler([FromBody] CreateProductRequest request,
            [FromServices] IProductManager productManager)
        {

            //when you want change object such as dto to model you can use Mapster(Adapt<>) likes AutoMapper
            var dto = request.Adapt<CreateProductDTO>();
            var resultProduct = await productManager.CreateProductAsync(dto);

            return TypedResults.Ok(new CreateProductResponse(resultProduct.Value));

        }
    }
}
