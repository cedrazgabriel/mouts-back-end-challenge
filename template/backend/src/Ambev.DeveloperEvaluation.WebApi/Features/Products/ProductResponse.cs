namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
