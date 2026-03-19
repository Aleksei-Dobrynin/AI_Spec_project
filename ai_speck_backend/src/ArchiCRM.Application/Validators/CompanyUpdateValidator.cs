using ArchiCRM.Application.DTOs.Organization;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class CompanyUpdateValidator : AbstractValidator<CompanyUpdateDto>
{
    public CompanyUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название компании обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.Inn)
            .Matches(@"^\d{14}$").When(x => !string.IsNullOrEmpty(x.Inn))
            .WithMessage("ИНН должен содержать 14 цифр");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Некорректный формат email");

        RuleForEach(x => x.BankAccounts).ChildRules(ba =>
        {
            ba.RuleFor(x => x.BankName)
                .NotEmpty().WithMessage("Название банка обязательно");

            ba.RuleFor(x => x.BankAccount)
                .NotEmpty().WithMessage("Номер счёта обязателен")
                .MaximumLength(500).WithMessage("Максимум 500 символов");
        });

        RuleFor(x => x.BankAccounts)
            .Must(accounts => accounts.Count == 0 || accounts.Count(a => a.IsPrimary) == 1)
            .WithMessage("Должен быть один основной счёт");
    }
}
