using ArchiCRM.Application.DTOs.Organization;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class DepartmentCreateValidator : AbstractValidator<DepartmentCreateDto>
{
    public DepartmentCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название подразделения обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");
    }
}

public class DepartmentUpdateValidator : AbstractValidator<DepartmentUpdateDto>
{
    public DepartmentUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название подразделения обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");
    }
}
