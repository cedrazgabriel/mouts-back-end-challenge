using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.CurrentUserId).NotEmpty();
        RuleFor(command => command.Description).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Price).GreaterThan(0);
    }
}
