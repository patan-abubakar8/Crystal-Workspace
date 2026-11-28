using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Validators;

public sealed class CreateAttendancePolicyRequestValidator : AbstractValidator<CreateAttendancePolicyRequest>
{
    public CreateAttendancePolicyRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.GraceMinutes).InclusiveBetween(0, 240);
        RuleFor(x => x.MinimumHours).GreaterThan(0).LessThanOrEqualTo(24);
    }
}
