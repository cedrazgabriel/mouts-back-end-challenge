using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

public static class SaleTestData
{
    public static Sale GenerateValidSale(params SaleItem[] items)
    {
        var saleItems = items.Length == 0
            ? [GenerateSaleItem(quantity: 1, unitPrice: 10)]
            : items;

        return new Sale(
            "SALE-001",
            DateTime.UtcNow,
            Guid.NewGuid(),
            "Customer Test",
            Guid.NewGuid(),
            "Branch Test",
            saleItems);
    }

    public static SaleItem GenerateSaleItem(int quantity, decimal unitPrice)
    {
        return new SaleItem(
            Guid.NewGuid(),
            "Product Test",
            quantity,
            unitPrice);
    }
}
