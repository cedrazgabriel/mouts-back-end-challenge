namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;

public class CreateProductRequest
{
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
