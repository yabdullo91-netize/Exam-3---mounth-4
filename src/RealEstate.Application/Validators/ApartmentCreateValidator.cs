using FluentValidation;
using RealEstate.Application.DTOs.Property;

namespace RealEstate.Application.Validators;

public class ApartmentCreateValidator : AbstractValidator<ApartmentCreateDto>
{
    public ApartmentCreateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Заголовок обязателен").MaximumLength(150);
        RuleFor(x => x.MonthlyRent).GreaterThan(0).WithMessage("Цена аренды должна быть больше нуля");
        RuleFor(x => x.Area).GreaterThan(0).WithMessage("Площадь должна быть больше нуля");
        RuleFor(x => x.Rooms).GreaterThan(0).WithMessage("Количество комнат должно быть больше нуля");
        RuleFor(x => x.Floor).GreaterThan(0).WithMessage("Этаж должен быть больше нуля");
        RuleFor(x => x.TotalFloors).GreaterThan(0).WithMessage("Всего этажей должно быть больше нуля");
        RuleFor(x => x.Floor).LessThanOrEqualTo(x => x.TotalFloors).WithMessage("Этаж не может быть больше, чем всего этажей");
    }
}
