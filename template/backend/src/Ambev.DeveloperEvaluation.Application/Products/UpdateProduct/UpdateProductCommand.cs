using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

public class UpdateProductCommand : IRequest<ProductResult>
{
    public Guid Id { get; set; }
    public Guid CurrentUserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
