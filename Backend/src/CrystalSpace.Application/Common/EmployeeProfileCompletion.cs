using CrystalSpace.Domain.Entities;

namespace CrystalSpace.Application.Common;

/// <summary>
/// Scores how complete an employee profile is. Used by the directory, the profile
/// header and the onboarding checklist so every surface reports the same number.
/// </summary>
public static class EmployeeProfileCompletion
{
    public static int Calculate(Employee employee)
    {
        var checks = new[]
        {
            !string.IsNullOrWhiteSpace(employee.FirstName),
            !string.IsNullOrWhiteSpace(employee.LastName),
            !string.IsNullOrWhiteSpace(employee.Email),
            !string.IsNullOrWhiteSpace(employee.PhoneNumber),
            employee.DateOfBirth.HasValue,
            !string.IsNullOrWhiteSpace(employee.Gender),
            !string.IsNullOrWhiteSpace(employee.PhotoUrl),
            !string.IsNullOrWhiteSpace(employee.Address),
            employee.DepartmentId != Guid.Empty,
            employee.DesignationId != Guid.Empty,
            employee.ManagerId.HasValue,
            !string.IsNullOrWhiteSpace(employee.WorkLocation),
            employee.DateOfJoining != default,
            !string.IsNullOrWhiteSpace(employee.BankAccountNumber),
            employee.ProbationEndsAt.HasValue || employee.ConfirmationDate.HasValue
        };

        return (int)Math.Round(checks.Count(check => check) * 100d / checks.Length);
    }
}
