using ArchiCRM.Application.DTOs.Auth;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class UserCreateValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateValidator()
    {
        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Обязательное поле")
            .MaximumLength(100).WithMessage("Максимум 100 символов");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Обязательное поле")
            .MinimumLength(8).WithMessage("Минимум 8 символов");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Некорректный email");

        RuleFor(x => x.Roles)
            .NotEmpty().WithMessage("Укажите хотя бы одну роль");
    }
}
