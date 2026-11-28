using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record PublicJobDto(
    Guid Id, string Title, string Slug, string Description, string Requirements, string Location,
    string EmploymentType, decimal? SalaryMin, decimal? SalaryMax, string Currency,
    string CompanyName, DateTime? PublishedAt);



public sealed record PublicOfferDto(
    string CompanyName, string CandidateName, string Position, decimal Salary, string Currency,
    DateOnly JoiningDate, string Status, DateTime? ExpiresAt, string? Benefits);
