using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Validators;

public sealed class CreateDesignationRequestValidator : AbstractValidator<CreateDesignationRequest>
{
    public CreateDesignationRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Level).GreaterThanOrEqualTo(1);
    }
}
