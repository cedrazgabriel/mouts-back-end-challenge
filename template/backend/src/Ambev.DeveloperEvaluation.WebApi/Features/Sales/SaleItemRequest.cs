namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales;

public class SaleItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
