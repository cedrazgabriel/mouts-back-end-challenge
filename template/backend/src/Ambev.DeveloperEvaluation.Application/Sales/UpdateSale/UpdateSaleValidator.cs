using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleValidator : AbstractValidator<UpdateSaleCommand>
{
    public UpdateSaleValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.SaleNumber).NotEmpty().MaximumLength(50);
        RuleFor(command => command.SaleDate).NotEmpty();
        RuleFor(command => command.CustomerId).NotEmpty();
        RuleFor(command => command.CustomerName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.BranchId).NotEmpty();
        RuleFor(command => command.BranchName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Items).NotEmpty();

        RuleForEach(command => command.Items).ChildRules(item =>
        {
            item.RuleFor(saleItem => saleItem.ProductId).NotEmpty();
            item.RuleFor(saleItem => saleItem.ProductName).NotEmpty().MaximumLength(100);
            item.RuleFor(saleItem => saleItem.Quantity).InclusiveBetween(1, 20);
            item.RuleFor(saleItem => saleItem.UnitPrice).GreaterThan(0);
        });
    }
}
