using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AttendanceDayDto(DateOnly Date, double Hours, string Status, DateTime? ClockIn, DateTime? ClockOut, string WorkMode);



public sealed record AttendancePolicyDto(
    Guid Id, string Name, Guid? DepartmentId, string WorkStartTime, string WorkEndTime,
    int GraceMinutes, double MinimumHours, double HalfDayHours, string WeekendDays,
    bool AllowRemote, bool IpRestricted, bool IsDefault, bool IsActive);



public sealed record AttendancePolicySummaryDto(int TotalPolicies, int ActivePolicies, int DefaultPolicies);



public sealed class AttendanceQuery : PageQuery
{
    public Guid? EmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public AttendanceStatus? Status { get; set; }
}



public sealed record AttendanceRecordDto(
    Guid Id, Guid EmployeeId, string EmployeeName, string? EmployeeCode, string? DepartmentName,
    DateOnly Date, DateTime? ClockIn, DateTime? ClockOut, int TotalMinutes,
    string Status, string WorkMode, string? IpAddress, bool IsRegularized, string? Notes);



public sealed record AttendanceSummaryDto(
    Guid EmployeeId, int Year, int Month, int TotalDays, int PresentDays, int LateDays,
    int AbsentDays, int LeaveDays, double TotalHours, double OvertimeHours,
    double AttendanceRate, IReadOnlyList<AttendanceDayDto> Days);



public sealed record AttendanceTodayDto(AttendanceRecordDto? Record, bool IsClockedIn, string? PolicyName, string? WorkStart, string? WorkEnd);



public sealed record CorrectAttendanceRequest(DateTime? ClockIn, DateTime? ClockOut, AttendanceStatus? Status, string? Notes);



public sealed record CreateAttendancePolicyRequest(
    string Name, Guid? DepartmentId, TimeOnly WorkStartTime, TimeOnly WorkEndTime,
    int GraceMinutes, double MinimumHours, double HalfDayHours, string WeekendDays,
    bool AllowRemote, bool IpRestricted, bool IsDefault);



public sealed record CreateRegularizationRequest(DateOnly Date, DateTime? RequestedClockIn, DateTime? RequestedClockOut, string Reason);



public sealed record OrgAttendanceOverviewDto(
    DateOnly Date, int TotalEmployees, int Present, int Late, int Absent, int OnLeave,
    int Remote, IReadOnlyList<AttendanceRecordDto> Records);



public sealed record PunchRequest(string Action, WorkMode? WorkMode, string? Notes);



public sealed record RegularizationDto(
    Guid Id, Guid EmployeeId, string EmployeeName, DateOnly Date,
    DateTime? RequestedClockIn, DateTime? RequestedClockOut, string Reason,
    string Status, string? ReviewComment, DateTime CreatedAt);



public sealed record ReviewRegularizationRequest(string Decision, string? Comment);



public sealed record UpdateAttendancePolicyRequest(
    string Name, Guid? DepartmentId, TimeOnly WorkStartTime, TimeOnly WorkEndTime,
    int GraceMinutes, double MinimumHours, double HalfDayHours, string WeekendDays,
    bool AllowRemote, bool IpRestricted, bool IsDefault, bool IsActive);
