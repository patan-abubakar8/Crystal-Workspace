using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Validators;

public sealed class CreateOnboardingRequestValidator : AbstractValidator<CreateOnboardingRequest>
{
    public CreateOnboardingRequestValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.OwnerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.OwnerEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.EmployeeCount).GreaterThanOrEqualTo(0);
    }
}
