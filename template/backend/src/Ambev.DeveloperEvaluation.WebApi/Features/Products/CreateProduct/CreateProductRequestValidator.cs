using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(request => request.Description).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Price).GreaterThan(0);
    }
}
