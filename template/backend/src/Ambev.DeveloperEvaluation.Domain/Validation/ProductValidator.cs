using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class ProductValidator : AbstractValidator<Product>
{
    public ProductValidator()
    {
        RuleFor(product => product.Description).NotEmpty().MaximumLength(200);
        RuleFor(product => product.Price).GreaterThan(0);
    }
}
