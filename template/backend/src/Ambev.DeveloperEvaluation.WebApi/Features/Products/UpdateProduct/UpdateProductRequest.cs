namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct;

public class UpdateProductRequest
{
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
