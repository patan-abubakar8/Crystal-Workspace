using CrystalSpace.Application.DTOs;
using FluentValidation;

namespace CrystalSpace.Application.Validators;

public sealed class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    public CreateDepartmentRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Code).MaximumLength(40);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Category).MaximumLength(80);
        RuleFor(x => x.LogoUrl).MaximumLength(1024);
        RuleFor(x => x.Location).MaximumLength(160);
        RuleFor(x => x.OfficeLocation).MaximumLength(160);
        RuleFor(x => x.CostCenterCode).MaximumLength(60);
        RuleFor(x => x.Email).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.ContactNumber).MaximumLength(40);
    }
}

public sealed class UpdateDepartmentRequestValidator : AbstractValidator<UpdateDepartmentRequest>
{
    public UpdateDepartmentRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Code).MaximumLength(40);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Category).MaximumLength(80);
        RuleFor(x => x.LogoUrl).MaximumLength(1024);
        RuleFor(x => x.Location).MaximumLength(160);
        RuleFor(x => x.OfficeLocation).MaximumLength(160);
        RuleFor(x => x.CostCenterCode).MaximumLength(60);
        RuleFor(x => x.Email).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.ContactNumber).MaximumLength(40);
    }
}

public sealed class AssignDepartmentEmployeesRequestValidator
    : AbstractValidator<AssignDepartmentEmployeesRequest>
{
    public AssignDepartmentEmployeesRequestValidator()
    {
        RuleFor(x => x.EmployeeIds).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}

public sealed class ArchiveDepartmentRequestValidator : AbstractValidator<ArchiveDepartmentRequest>
{
    public ArchiveDepartmentRequestValidator()
    {
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}
