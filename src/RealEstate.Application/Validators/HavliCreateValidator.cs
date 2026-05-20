using FluentValidation;
using RealEstate.Application.DTOs.Property;

namespace RealEstate.Application.Validators;

public class HavliCreateValidator : AbstractValidator<HavliCreateDto>
{
    public HavliCreateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Заголовок обязателен").MaximumLength(150);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Цена должна быть больше нуля");
        RuleFor(x => x.Area).GreaterThan(0).WithMessage("Площадь должна быть больше нуля");
        RuleFor(x => x.LandArea).GreaterThan(0).WithMessage("Площадь участка должна быть больше нуля");
        RuleFor(x => x.Rooms).GreaterThan(0).WithMessage("Количество комнат должно быть больше нуля");
    }
}
