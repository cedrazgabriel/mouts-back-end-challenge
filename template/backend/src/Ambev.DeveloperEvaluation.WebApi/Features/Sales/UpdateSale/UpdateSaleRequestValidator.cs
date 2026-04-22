using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;

public class UpdateSaleRequestValidator : AbstractValidator<UpdateSaleRequest>
{
    public UpdateSaleRequestValidator()
    {
        RuleFor(request => request.SaleNumber).NotEmpty().MaximumLength(50);
        RuleFor(request => request.SaleDate).NotEmpty();
        RuleFor(request => request.CustomerId).NotEmpty();
        RuleFor(request => request.CustomerName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.BranchId).NotEmpty();
        RuleFor(request => request.BranchName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Items).NotEmpty();

        RuleForEach(request => request.Items).ChildRules(item =>
        {
            item.RuleFor(saleItem => saleItem.ProductId).NotEmpty();
            item.RuleFor(saleItem => saleItem.ProductName).NotEmpty().MaximumLength(100);
            item.RuleFor(saleItem => saleItem.Quantity).InclusiveBetween(1, 20);
            item.RuleFor(saleItem => saleItem.UnitPrice).GreaterThan(0);
        });
    }
}
