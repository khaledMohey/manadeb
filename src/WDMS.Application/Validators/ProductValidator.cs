using FluentValidation;
using WDMS.Application.DTOs;

namespace WDMS.Application.Validators;

public class ProductCreateUpdateValidator : AbstractValidator<ProductCreateUpdateDto>
{
    public ProductCreateUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SalePrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PurchasePrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CurrentQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(30);
    }
}
