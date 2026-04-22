using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents one product line in a sale.
/// </summary>
public class SaleItem : BaseEntity
{
    public Guid SaleId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    public SaleItem()
    {
    }

    public SaleItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        ProductName = productName;
        ApplyPricing(quantity, unitPrice);
    }

    public void Update(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cancelled items cannot be updated");

        ProductId = productId;
        ProductName = productName;
        ApplyPricing(quantity, unitPrice);
    }

    public void Cancel()
    {
        if (IsCancelled)
            return;

        IsCancelled = true;
        CancelledAt = DateTime.UtcNow;
        TotalAmount = 0;
    }

    private void ApplyPricing(int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Item quantity must be greater than zero");

        if (quantity > 20)
            throw new InvalidOperationException("It is not possible to sell more than 20 identical items");

        if (unitPrice <= 0)
            throw new InvalidOperationException("Unit price must be greater than zero");

        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountPercentage = CalculateDiscountPercentage(quantity);

        var grossAmount = Quantity * UnitPrice;
        DiscountAmount = grossAmount * DiscountPercentage;
        TotalAmount = grossAmount - DiscountAmount;
    }

    private static decimal CalculateDiscountPercentage(int quantity)
    {
        if (quantity >= 10)
            return 0.20m;

        if (quantity >= 4)
            return 0.10m;

        return 0m;
    }
}
