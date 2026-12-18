using CrystalSpace.Application.DTOs;
using FluentValidation;

namespace CrystalSpace.Application.Validators;

public sealed class StartEmployeeChecklistRequestValidator : AbstractValidator<StartEmployeeChecklistRequest>
{
    public StartEmployeeChecklistRequestValidator()
    {
        RuleFor(x => x.TemplateName).MaximumLength(160);

        RuleFor(x => x.Notes).MaximumLength(1000);

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            item.RuleFor(x => x.Description).MaximumLength(1000);
            item.RuleFor(x => x.Category).MaximumLength(80);
        });

        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .When(x => x.StartDate is not null && x.DueDate is not null)
            .WithMessage("The due date cannot be before the start date");
    }
}

public sealed class AddChecklistTaskRequestValidator : AbstractValidator<AddChecklistTaskRequest>
{
    public AddChecklistTaskRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Category).MaximumLength(80);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
