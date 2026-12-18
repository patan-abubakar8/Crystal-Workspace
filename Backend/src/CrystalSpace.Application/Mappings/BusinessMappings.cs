using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Mappings;

public static class BusinessMappings
{
    public static RequisitionDto ToDto(this JobRequisition r, string departmentName) => new(
        r.Id, r.Title, r.DepartmentId, departmentName, r.DesignationId, r.Headcount,
        r.EmploymentType.ToString(), r.Priority.ToString(), r.Status.ToString(),
        r.Justification, r.TargetDate, r.CreatedAt);

    public static JobPostingDto ToDto(this JobPosting j, int applicationCount) => new(
        j.Id, j.RequisitionId, j.Title, j.Slug, j.Description, j.Requirements, j.Location,
        j.EmploymentType.ToString(), j.SalaryMin, j.SalaryMax, j.Currency, j.Status.ToString(),
        j.Openings, j.DepartmentId, null, j.PublishedAt, j.ClosedAt, applicationCount);

    public static PublicJobDto ToPublicDto(this JobPosting j, string companyName) => new(
        j.Id, j.Title, j.Slug, j.Description, j.Requirements, j.Location, j.EmploymentType.ToString(),
        j.SalaryMin, j.SalaryMax, j.Currency, companyName, j.PublishedAt);

    public static CandidateDto ToDto(this Candidate c) => new(
        c.Id, c.FirstName, c.LastName, c.FullName, c.Email, c.Phone, c.ResumeUrl, c.LinkedInUrl,
        c.Source, c.CurrentCompany, c.ExperienceYears, c.CurrentCtc, c.ExpectedCtc, c.Notes);

    public static ApplicationDto ToDto(this JobApplication a) => new(
        a.Id, a.JobPostingId, a.JobPosting?.Title ?? string.Empty, a.CandidateId,
        a.Candidate?.FullName ?? string.Empty, a.Candidate?.Email ?? string.Empty,
        a.Stage.ToString(), a.AppliedAt, a.CoverLetter, a.Score, a.RejectionReason);

    public static InterviewDto ToDto(this Interview i, string candidateName, string jobTitle, string interviewerName) => new(
        i.Id, i.ApplicationId, candidateName, jobTitle, i.Round, i.Type, i.ScheduledAt,
        i.DurationMinutes, i.InterviewerEmployeeId, interviewerName, i.Mode.ToString(),
        i.Status.ToString(), i.MeetingLink);

    public static InterviewFeedbackDto ToDto(this InterviewFeedback f, string interviewerName) => new(
        f.Id, f.InterviewId, interviewerName, f.Rating, f.Strengths, f.Weaknesses,
        f.Recommendation.ToString(), f.SubmittedAt);

    public static OfferDto ToDto(this Offer o) => new(
        o.Id, o.ApplicationId, o.Candidate?.FullName ?? string.Empty,
        o.Application?.JobPosting?.Title ?? string.Empty, o.Position, o.Salary, o.Currency,
        o.JoiningDate, o.Status.ToString(), o.Token, o.SentAt, o.RespondedAt, o.ExpiresAt, o.Benefits);

    public static ProjectDto ToDto(this Project p, int memberCount, int taskCount, int completedTasks) => new(
        p.Id, p.Name, p.Code, p.ClientName, p.CustomerId, p.Description, p.Priority.ToString(),
        p.ProjectType, p.StartDate, p.EndDate, p.Status.ToString(), p.BudgetedHours,
        p.BillableHoursBudget, p.BudgetAmount, p.HourlyRate, p.ManagerEmployeeId, null,
        memberCount, taskCount, completedTasks, p.Currency, p.ClientPortalEnabled,
        p.ClientApprovalRequired, p.ProgressPercent, p.ProgressMethod);

    public static ProjectMemberDto ToDto(this ProjectMember m) => new(
        m.Id, m.ProjectId, m.EmployeeId, m.Employee?.FullName ?? string.Empty,
        m.Employee?.EmployeeCode ?? string.Empty, m.Role, m.AllocatedHours, m.StartDate, m.EndDate);

    public static TaskDto ToDto(this TaskItem t) => new(
        t.Id, t.ProjectId, t.Project?.Name ?? string.Empty, t.ParentTaskId, t.Title, t.Description,
        t.Status.ToString(), t.Priority.ToString(), t.EstimatedHours, t.ActualHours,
        t.AssignedToEmployeeId, null, t.DueDate, t.CompletedAt);

    public static TimeLogDto ToDto(this TimeLog l) => new(
        l.Id, l.ProjectId, l.TaskId, l.EmployeeId, l.Employee?.FullName ?? string.Empty,
        l.Date, l.Hours, l.Billable, l.Description);

    public static BudgetAdjustmentDto ToDto(this ProjectBudgetAdjustment b, string requesterName) => new(
        b.Id, b.ProjectId, b.Title, b.Description, b.RequestedByEmployeeId, requesterName,
        b.HoursDelta, b.AmountDelta, b.Status.ToString(), b.ApprovedAt, b.Comments);

    public static CustomerDto ToDto(this Customer c, int projectCount) => new(
        c.Id, c.Name, c.ContactName, c.Email, c.Phone, c.Company, c.Address, c.TaxId,
        c.Notes, c.IsActive, projectCount, c.CreatedAt);

    public static AnnouncementDto ToDto(this Announcement a) => new(
        a.Id, a.Title, a.Body, a.Audience.ToString(), a.IsPublished, a.IsPinned,
        a.PublishedAt, a.ExpiresAt, a.CreatedAt);

    public static NotificationDto ToDto(this Notification n) =>
        new(n.Id, n.Title, n.Message, n.Type.ToString(), n.IsRead, n.Link, n.CreatedAt);

    public static ProjectMilestoneDto ToDto(this ProjectMilestone m) =>
        new(m.Id, m.ProjectId, m.Name, m.Description, m.DueDate, m.IsCompleted, m.CompletedAt);

    public static ProjectUpdateDto ToDto(this ProjectUpdate u) =>
        new(u.Id, u.ProjectId, u.Title, u.Body, u.Category, u.CompletedWork,
            u.WorkInProgress, u.UpcomingWork, u.Risks, u.Visibility.ToString(), u.PublishedAt);

    public static ClientRequirementDto ToDto(this ClientRequirement r) =>
        new(r.Id, r.ProjectId, r.Title, r.Description, r.RequestType, r.Priority.ToString(),
            r.DesiredDate, r.Status.ToString(), r.EstimatedHours, r.EstimatedValue, r.InternalDecision);

    public static ClientFeedbackDto ToDto(this ClientFeedback f) =>
        new(f.Id, f.ProjectId, f.Rating, f.Comment, f.RelatedItem, f.Status, f.ClientVisibleResponse);

    public static ProjectDocumentDto ToDto(this ProjectDocumentLink d) =>
        new(d.Id, d.ProjectId, d.Title, d.FileUrl, d.ClientVisible);
}
