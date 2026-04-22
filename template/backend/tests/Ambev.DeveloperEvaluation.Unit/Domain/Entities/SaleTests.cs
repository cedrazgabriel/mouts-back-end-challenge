using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleTests
{
    [Theory(DisplayName = "Given item quantity When calculating sale Then discount tier is applied")]
    [InlineData(3, 100, 0, 0, 300)]
    [InlineData(4, 100, 0.10, 40, 360)]
    [InlineData(9, 100, 0.10, 90, 810)]
    [InlineData(10, 100, 0.20, 200, 800)]
    [InlineData(20, 100, 0.20, 400, 1600)]
    public void Given_ItemQuantity_When_CalculatingSale_Then_DiscountTierIsApplied(
        int quantity,
        decimal unitPrice,
        decimal expectedDiscountPercentage,
        decimal expectedDiscountAmount,
        decimal expectedTotal)
    {
        var sale = SaleTestData.GenerateValidSale(SaleTestData.GenerateSaleItem(quantity, unitPrice));
        var item = sale.Items.Single();

        item.DiscountPercentage.Should().Be(expectedDiscountPercentage);
        item.DiscountAmount.Should().Be(expectedDiscountAmount);
        item.TotalAmount.Should().Be(expectedTotal);
        sale.TotalAmount.Should().Be(expectedTotal);
    }

    [Fact(DisplayName = "Given item quantity above 20 When creating item Then throws invalid operation")]
    public void Given_ItemQuantityAboveTwenty_When_CreatingItem_Then_ThrowsInvalidOperation()
    {
        var act = () => SaleTestData.GenerateSaleItem(21, 100);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("It is not possible to sell more than 20 identical items");
    }

    [Fact(DisplayName = "Given active sale When cancelling item Then item is cancelled and total is recalculated")]
    public void Given_ActiveSale_When_CancellingItem_Then_ItemIsCancelledAndTotalIsRecalculated()
    {
        var firstItem = SaleTestData.GenerateSaleItem(4, 100);
        firstItem.Id = Guid.NewGuid();
        var secondItem = SaleTestData.GenerateSaleItem(1, 50);
        secondItem.Id = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale(firstItem, secondItem);

        sale.CancelItem(firstItem.Id);

        firstItem.IsCancelled.Should().BeTrue();
        firstItem.TotalAmount.Should().Be(0);
        sale.TotalAmount.Should().Be(50);
        sale.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given active sale When cancelling sale Then sale and all items are cancelled")]
    public void Given_ActiveSale_When_CancellingSale_Then_SaleAndItemsAreCancelled()
    {
        var sale = SaleTestData.GenerateValidSale(
            SaleTestData.GenerateSaleItem(4, 100),
            SaleTestData.GenerateSaleItem(1, 50));

        sale.Cancel();

        sale.IsCancelled.Should().BeTrue();
        sale.TotalAmount.Should().Be(0);
        sale.Items.Should().OnlyContain(item => item.IsCancelled);
    }
}
