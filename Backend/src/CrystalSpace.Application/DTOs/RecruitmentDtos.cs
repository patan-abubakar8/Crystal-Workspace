using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record ApplicationDto(
    Guid Id, Guid JobPostingId, string JobTitle, Guid CandidateId, string CandidateName,
    string CandidateEmail, string Stage, DateTime AppliedAt, string? CoverLetter,
    double? Score, string? RejectionReason);



public sealed class ApplicationQuery : PageQuery
{
    public Guid? JobPostingId { get; set; }
    public ApplicationStage? Stage { get; set; }
}



public sealed record ApplyToJobRequest(
    Guid JobPostingId, string FirstName, string LastName, string Email, string Phone,
    string? ResumeUrl, string? LinkedInUrl, string? CoverLetter, double ExperienceYears,
    decimal? CurrentCtc, decimal? ExpectedCtc);



public sealed record CandidateDto(
    Guid Id, string FirstName, string LastName, string FullName, string Email, string Phone,
    string? ResumeUrl, string? LinkedInUrl, string Source, string? CurrentCompany,
    double ExperienceYears, decimal? CurrentCtc, decimal? ExpectedCtc, string? Notes);



public sealed record CreateCandidateRequest(
    string FirstName, string LastName, string Email, string Phone, string? ResumeUrl,
    string? LinkedInUrl, string? Source, string? CurrentCompany, double ExperienceYears,
    decimal? CurrentCtc, decimal? ExpectedCtc, string? Notes);



public sealed record CreateJobPostingRequest(
    Guid RequisitionId, string Title, string Description, string Requirements, string Location,
    EmploymentType EmploymentType, decimal? SalaryMin, decimal? SalaryMax, string? Currency,
    int Openings, Guid? HiringManagerEmployeeId, Guid? DepartmentId);



public sealed record CreateOfferRequest(
    Guid ApplicationId, string Position, decimal Salary, string? Currency,
    DateOnly JoiningDate, string? Benefits, DateTime? ExpiresAt);



public sealed record CreateRequisitionRequest(
    string Title, Guid DepartmentId, Guid? DesignationId, int Headcount,
    EmploymentType EmploymentType, Priority Priority, string? Justification, DateOnly? TargetDate);



public sealed record InterviewDto(
    Guid Id, Guid ApplicationId, string CandidateName, string JobTitle, int Round, string Type,
    DateTime ScheduledAt, int DurationMinutes, Guid InterviewerEmployeeId, string InterviewerName,
    string Mode, string Status, string? MeetingLink);



public sealed record InterviewFeedbackDto(
    Guid Id, Guid InterviewId, string InterviewerName, int Rating, string? Strengths,
    string? Weaknesses, string Recommendation, DateTime SubmittedAt);



public sealed record JobPostingDto(
    Guid Id, Guid RequisitionId, string Title, string Slug, string Description, string Requirements,
    string Location, string EmploymentType, decimal? SalaryMin, decimal? SalaryMax, string Currency,
    string Status, int Openings, Guid? DepartmentId, string? DepartmentName,
    DateTime? PublishedAt, DateTime? ClosedAt, int ApplicationCount);



public sealed record OfferDto(
    Guid Id, Guid ApplicationId, string CandidateName, string JobTitle, string Position,
    decimal Salary, string Currency, DateOnly JoiningDate, string Status, string Token,
    DateTime? SentAt, DateTime? RespondedAt, DateTime? ExpiresAt, string? Benefits);



public sealed record RequisitionDto(
    Guid Id, string Title, Guid DepartmentId, string DepartmentName, Guid? DesignationId,
    int Headcount, string EmploymentType, string Priority, string Status, string? Justification,
    DateOnly? TargetDate, DateTime CreatedAt);



public sealed record ReviewRequisitionRequest(string Decision, string? Comment);



public sealed record ScheduleInterviewRequest(
    Guid ApplicationId, int Round, string Type, DateTime ScheduledAt, int DurationMinutes,
    Guid InterviewerEmployeeId, InterviewMode Mode, string? MeetingLink, string? Notes);



public sealed record SubmitInterviewFeedbackRequest(
    int Rating, string? Strengths, string? Weaknesses, InterviewRecommendation Recommendation);



public sealed record UpdateApplicationStageRequest(ApplicationStage Stage, string? RejectionReason, double? Score);



public sealed record UpdateCandidateRequest(
    string FirstName, string LastName, string Email, string Phone, string? ResumeUrl,
    string? LinkedInUrl, string? Source, string? CurrentCompany, double ExperienceYears,
    decimal? CurrentCtc, decimal? ExpectedCtc, string? Notes);



public sealed record UpdateJobPostingRequest(
    string Title, string Description, string Requirements, string Location, EmploymentType EmploymentType,
    decimal? SalaryMin, decimal? SalaryMax, string? Currency, int Openings,
    Guid? HiringManagerEmployeeId, Guid? DepartmentId);



public sealed record UpdateRequisitionRequest(
    string Title, Guid DepartmentId, Guid? DesignationId, int Headcount,
    EmploymentType EmploymentType, Priority Priority, string? Justification, DateOnly? TargetDate);
