using FluentValidation;
using RealEstate.Application.DTOs.Sale;

namespace RealEstate.Application.Validators;

public class SaleCreateValidator : AbstractValidator<SaleCreateDto>
{
    public SaleCreateValidator()
    {
        RuleFor(x => x.PropertyId).NotEmpty().WithMessage("Идентификатор недвижимости обязателен");
    }
}
