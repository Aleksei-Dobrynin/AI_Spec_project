using ArchiCRM.Application.DTOs.Auth;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Login).NotEmpty().WithMessage("Обязательное поле");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Обязательное поле");
    }
}
