using ArchiCRM.Application.DTOs.Organization;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class EmployeeCreateValidator : AbstractValidator<EmployeeCreateDto>
{
    public EmployeeCreateValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Некорректный формат email");

        RuleFor(x => x.PositionId)
            .GreaterThan(0).WithMessage("Должность обязательна");
    }
}

public class EmployeeUpdateValidator : AbstractValidator<EmployeeUpdateDto>
{
    public EmployeeUpdateValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Некорректный формат email");

        RuleFor(x => x.PositionId)
            .GreaterThan(0).WithMessage("Должность обязательна");
    }
}
