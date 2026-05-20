using FluentValidation;
using RealEstate.Application.DTOs.Rental;

namespace RealEstate.Application.Validators;

public class RentalCreateValidator : AbstractValidator<RentalCreateDto>
{
    public RentalCreateValidator()
    {
        RuleFor(x => x.PropertyId).NotEmpty().WithMessage("Идентификатор недвижимости обязателен");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Дата начала обязательна");
    }
}
