using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;

namespace eCommerce.BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(prod => prod.ProductId)
            .NotEmpty().WithMessage("Product ID is required.");

        RuleFor(prod => prod.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(50).WithMessage("Product name cannot exceed 50 characters.");

        RuleFor(prod => prod.Category)
            .NotNull().WithMessage("Category is required.")
            .IsInEnum().WithMessage("Invalid category.");

        RuleFor(prod => prod.UnitPrice)
            .InclusiveBetween(0, double.MaxValue).WithMessage($"Unit price must be between 0 and a {double.MaxValue}.");

        RuleFor(prod => prod.QuantityInStock)
            .InclusiveBetween(0, int.MaxValue).WithMessage($"Quantity in stock must be between 0 and {int.MaxValue}.");
    }
}