using ArchiCRM.Application.DTOs.Profile;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Обязательное поле");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Обязательное поле")
            .MinimumLength(8).WithMessage("Минимум 8 символов")
            .Matches(@"[0-9]").WithMessage("Должен содержать хотя бы одну цифру")
            .Matches(@"[a-zA-Z]").WithMessage("Должен содержать хотя бы одну букву");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Пароли не совпадают");
    }
}
