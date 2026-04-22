using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(command => command.CurrentUserId).NotEmpty();
        RuleFor(command => command.Description).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Price).GreaterThan(0);
    }
}
