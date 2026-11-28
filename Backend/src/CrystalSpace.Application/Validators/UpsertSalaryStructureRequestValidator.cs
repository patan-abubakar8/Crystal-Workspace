using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Validators;

public sealed class UpsertSalaryStructureRequestValidator : AbstractValidator<UpsertSalaryStructureRequest>
{
    public UpsertSalaryStructureRequestValidator()
    {
        RuleFor(x => x.Basic).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Hra).GreaterThanOrEqualTo(0);
    }
}
