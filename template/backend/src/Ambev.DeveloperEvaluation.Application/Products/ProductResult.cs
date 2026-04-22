namespace Ambev.DeveloperEvaluation.Application.Products;

public class ProductResult
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
