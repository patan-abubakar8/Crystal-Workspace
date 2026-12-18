using CrystalSpace.Application.DTOs;
using FluentValidation;

namespace CrystalSpace.Application.Validators;

public sealed class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.MiddleName).MaximumLength(80);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PersonalEmail).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.PersonalEmail));
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.AlternatePhone).MaximumLength(30);
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.DesignationId).NotEmpty();
        RuleFor(x => x.DateOfJoining).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.WorkMode).IsInEnum();
        RuleFor(x => x.EmploymentType).IsInEnum();
        RuleFor(x => x.JobTitle).MaximumLength(160);
        RuleFor(x => x.PhotoUrl).MaximumLength(512);
        RuleFor(x => x.WeeklyWorkingDays).InclusiveBetween(1, 7).When(x => x.WeeklyWorkingDays.HasValue);
        RuleFor(x => x.ProbationPeriodMonths).InclusiveBetween(0, 24).When(x => x.ProbationPeriodMonths.HasValue);
        RuleFor(x => x.NoticePeriodDays).InclusiveBetween(0, 365).When(x => x.NoticePeriodDays.HasValue);
    }
}
