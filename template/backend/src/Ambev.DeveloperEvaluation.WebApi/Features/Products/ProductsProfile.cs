using Ambev.DeveloperEvaluation.Application.Products;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

public class ProductsProfile : Profile
{
    public ProductsProfile()
    {
        CreateMap<CreateProduct.CreateProductRequest, CreateProductCommand>();
        CreateMap<UpdateProduct.UpdateProductRequest, UpdateProductCommand>();
        CreateMap<ProductResult, ProductResponse>();
    }
}
