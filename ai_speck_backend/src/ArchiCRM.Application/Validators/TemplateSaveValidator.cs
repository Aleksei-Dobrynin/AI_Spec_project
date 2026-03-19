using ArchiCRM.Application.DTOs.Templates;
using FluentValidation;

namespace ArchiCRM.Application.Validators;

public class TemplateSaveValidator : AbstractValidator<TemplateSaveDto>
{
    public TemplateSaveValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Код обязателен")
            .MaximumLength(100).WithMessage("Максимум 100 символов")
            .Matches(@"^[a-z0-9_]+$").WithMessage("Код может содержать только строчные латинские буквы, цифры и подчёркивание");

        RuleFor(x => x.ContractTypeId)
            .GreaterThan(0).WithMessage("Тип контракта обязателен");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Порядок сортировки >= 0");

        RuleForEach(x => x.StageGroups).SetValidator(new StageGroupSaveValidator());
        RuleForEach(x => x.PaymentSchedule).SetValidator(new PaymentScheduleSaveValidator());
    }
}

public class StageGroupSaveValidator : AbstractValidator<StageGroupSaveDto>
{
    public StageGroupSaveValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название группы обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleForEach(x => x.StageItems).SetValidator(new StageItemSaveValidator());
    }
}

public class StageItemSaveValidator : AbstractValidator<StageItemSaveDto>
{
    public StageItemSaveValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название подэтапа обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Код подэтапа обязателен")
            .MaximumLength(100).WithMessage("Максимум 100 символов")
            .Matches(@"^[A-Z0-9_]+$").WithMessage("Код может содержать только заглавные латинские буквы, цифры и подчёркивание");

        RuleFor(x => x.PlannedDurationDays)
            .GreaterThan(0).WithMessage("Длительность должна быть > 0");

        RuleFor(x => x.OffsetDays)
            .GreaterThanOrEqualTo(0).WithMessage("Смещение >= 0");

        RuleFor(x => x.OffsetReference)
            .Must(v => v is "contract_start" or "previous_item" or "group_start")
            .WithMessage("Допустимые значения: contract_start, previous_item, group_start");

        RuleFor(x => x.SpecializationId)
            .GreaterThan(0).WithMessage("Специализация обязательна");

        RuleForEach(x => x.RequiredDocs).SetValidator(new RequiredDocSaveValidator());
    }
}

public class RequiredDocSaveValidator : AbstractValidator<RequiredDocSaveDto>
{
    public RequiredDocSaveValidator()
    {
        RuleFor(x => x.DocName)
            .NotEmpty().WithMessage("Название документа обязательно")
            .MaximumLength(255).WithMessage("Максимум 255 символов");

        RuleFor(x => x.DocTypeId)
            .GreaterThan(0).WithMessage("Тип документа обязателен");

        RuleFor(x => x.DocPurposeId)
            .GreaterThan(0).WithMessage("Назначение документа обязательно");
    }
}

public class PaymentScheduleSaveValidator : AbstractValidator<PaymentScheduleSaveDto>
{
    public PaymentScheduleSaveValidator()
    {
        RuleFor(x => x.ItemTypeId)
            .GreaterThan(0).WithMessage("Тип платежа обязателен");

        RuleFor(x => x.AmountModeId)
            .GreaterThan(0).WithMessage("Режим суммы обязателен");

        RuleFor(x => x.AmountValue)
            .GreaterThan(0).WithMessage("Сумма должна быть > 0");

        RuleFor(x => x.PaymentTermDays)
            .GreaterThanOrEqualTo(0).WithMessage("Срок оплаты >= 0 дней");
    }
}
