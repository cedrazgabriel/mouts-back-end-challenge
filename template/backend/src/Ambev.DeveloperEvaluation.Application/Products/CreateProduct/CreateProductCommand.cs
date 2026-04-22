using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.CreateProduct;

public class CreateProductCommand : IRequest<ProductResult>
{
    public Guid CurrentUserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
