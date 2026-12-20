using CrystalSpace.Domain.Enums;
using System.Net;
using CrystalSpace.Application.Mappings;
using System.Net.Sockets;
using System.Security.Cryptography;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CrystalSpace.Application.Services;

public sealed class AuthService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IEmailSender emailSender,
    IDateTimeProvider clock,
    ILogger<AuthService> logger) : IAuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    public async Task<AuthSessionDto> RegisterTenantAsync(RegisterTenantRequest request, CancellationToken ct = default)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        var email = NormalizeEmail(request.Email);

        if (await unitOfWork.Platform.SlugExistsAsync(slug, ct))
            throw new ConflictException($"The workspace slug '{slug}' is already taken");

        if (await unitOfWork.Identity.GetByEmailAsync(email, ct) is not null)
            throw new ConflictException("An account with this email already exists");

        var plan = await unitOfWork.Platform.Plans.Query()
            .Where(p => p.IsActive && p.Slug == (request.PlanSlug ?? "pro"))
            .FirstOrDefaultAsync(ct)
            ?? await unitOfWork.Platform.Plans.Query()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .FirstOrDefaultAsync(ct);

        var now = clock.UtcNow;
        var tenant = new Tenant
        {
            CompanyName = request.CompanyName.Trim(),
            Slug = slug,
            OwnerName = request.OwnerName.Trim(),
            OwnerEmail = email,
            Phone = request.Phone,
            Country = request.Country,
            Status = plan?.TrialDays > 0 ? TenantStatus.Trial : TenantStatus.Active,
            PlanId = plan?.Id,
            TrialEndsAt = plan is null ? null : now.AddDays(plan.TrialDays),
            MaxUsers = plan?.MaxUsers,
            Timezone = "UTC",
            Currency = "USD"
        };
        await unitOfWork.Platform.AddAsync(tenant, ct);

        if (plan is not null)
        {
            await unitOfWork.Platform.Subscriptions.AddAsync(new Subscription
            {
                TenantId = tenant.Id,
                PlanId = plan.Id,
                BillingCycle = BillingCycle.Monthly,
                Status = SubscriptionStatus.Active,
                StartsAt = now,
                Amount = plan.PriceMonthly,
                Currency = "USD"
            }, ct);
        }

        var roles = await ProvisionRolesAsync(tenant.Id, ct);

        var department = new Department { TenantId = tenant.Id, Name = "General", Code = "GEN", Description = "Default department" };
        var designation = new Designation { TenantId = tenant.Id, Title = "Administrator", Level = 6, Description = "Workspace owner" };
        await unitOfWork.Organization.Departments.AddAsync(department, ct);
        await unitOfWork.Organization.Designations.AddAsync(designation, ct);

        var (firstName, lastName) = SplitName(request.OwnerName);
        var adminRole = roles["TenantAdmin"];
        var admin = new User
        {
            TenantId = tenant.Id,
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = request.Phone,
            RoleId = adminRole.Id,
            Role = adminRole,
            IsActive = true,
            EmailVerified = true,
            LastLoginAt = now,
            LastLoginIp = currentUser.IpAddress
        };
        await unitOfWork.Identity.AddAsync(admin, ct);

        var employee = new Employee
        {
            TenantId = tenant.Id,
            UserId = admin.Id,
            EmployeeCode = "EMP-0001",
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = request.Phone ?? string.Empty,
            DateOfJoining = now.Date,
            EmploymentType = EmploymentType.FullTime,
            Status = EmployeeStatus.Active,
            DepartmentId = department.Id,
            DesignationId = designation.Id,
            OnboardingStatus = EmploymentOnboardingStatus.Approved
        };
        department.ManagerEmployeeId = employee.Id;
        await unitOfWork.Organization.AddAsync(employee, ct);

        await ProvisionWorkspaceDefaultsAsync(tenant.Id, employee.Id, request.CompanyName.Trim(), ct);
        await unitOfWork.Identity.LoginAudits.AddAsync(NewLoginAudit(admin, true), ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Provisioned tenant {Slug} ({TenantId}) for {Email}", tenant.Slug, tenant.Id, email);

        var permissions = await unitOfWork.Identity.GetPermissionKeysAsync(adminRole.Id, ct);
        return await CreateSessionAsync(admin, tenant, adminRole.Name, permissions, employee.Id, tenant.Plan?.Name, ct);
    }

    public async Task<AuthSessionDto> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await unitOfWork.Identity.GetByEmailAsync(email, ct);

        if (user is null)
        {
            await RecordFailedLoginAsync(null, email, ct);
            throw new AuthenticationException("Invalid email or password");
        }

        var now = clock.UtcNow;

        if (user.LockoutEndsAt is { } lockout && lockout > now)
            throw new AuthenticationException($"Account locked until {lockout:u}. Try again later.");

        if (!user.IsActive)
            throw new ForbiddenException("This account has been disabled");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.LockoutEndsAt = now.Add(LockoutDuration);
                user.FailedLoginAttempts = 0;
                logger.LogWarning("Account {Email} locked after repeated failures", email);
            }

            await RecordFailedLoginAsync(user, email, ct);
            await unitOfWork.SaveChangesAsync(ct);
            throw new AuthenticationException("Invalid email or password");
        }

        if (user.TenantId is { } tenantId && !await IsIpAllowedAsync(tenantId, currentUser.IpAddress, ct))
            throw new ForbiddenException("Sign-in is not allowed from this IP address");

        user.FailedLoginAttempts = 0;
        user.LockoutEndsAt = null;
        user.LastLoginAt = now;
        user.LastLoginIp = currentUser.IpAddress;

        await unitOfWork.Identity.LoginAudits.AddAsync(NewLoginAudit(user, true), ct);
        await unitOfWork.SaveChangesAsync(ct);

        var tenant = user.TenantId is { } id ? await unitOfWork.Platform.FindAsync(id, ct) : null;
        var permissions = user.RoleId is { } roleId
            ? await unitOfWork.Identity.GetPermissionKeysAsync(roleId, ct)
            : [];
        var employee = await unitOfWork.Organization.GetByUserIdAsync(user.Id, ct);
        var planName = tenant?.PlanId is { } planId
            ? (await unitOfWork.Platform.Plans.FindAsync(planId, ct))?.Name
            : null;

        return await CreateSessionAsync(
            user,
            tenant,
            user.Role?.Name ?? (user.IsPlatformAdmin ? "PlatformAdmin" : "Employee"),
            permissions,
            employee?.Id,
            planName,
            ct);
    }

    public async Task<AuthSessionDto> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new AuthenticationException("Refresh token is required");

        var stored = await unitOfWork.Identity.RefreshTokens.Query()
            .FirstOrDefaultAsync(t => t.Token == refreshToken, ct)
            ?? throw new AuthenticationException("Invalid refresh token");

        if (!stored.IsActive)
            throw new AuthenticationException("Refresh token has expired or been revoked");

        var user = await unitOfWork.Identity.GetWithRoleAsync(stored.UserId, ct)
            ?? throw new AuthenticationException("User no longer exists");

        if (!user.IsActive)
            throw new ForbiddenException("This account has been disabled");

        stored.RevokedAt = clock.UtcNow;

        var tenant = user.TenantId is { } tenantId ? await unitOfWork.Platform.FindAsync(tenantId, ct) : null;
        var permissions = user.RoleId is { } roleId
            ? await unitOfWork.Identity.GetPermissionKeysAsync(roleId, ct)
            : [];
        var employee = await unitOfWork.Organization.GetByUserIdAsync(user.Id, ct);
        var planName = tenant?.PlanId is { } planId
            ? (await unitOfWork.Platform.Plans.FindAsync(planId, ct))?.Name
            : null;

        return await CreateSessionAsync(
            user,
            tenant,
            user.Role?.Name ?? (user.IsPlatformAdmin ? "PlatformAdmin" : "Employee"),
            permissions,
            employee?.Id,
            planName,
            ct);
    }

    public async Task<OperationResult> LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            var stored = await unitOfWork.Identity.RefreshTokens.Query()
                .FirstOrDefaultAsync(t => t.Token == refreshToken, ct);

            if (stored is { RevokedAt: null })
            {
                stored.RevokedAt = clock.UtcNow;
                await unitOfWork.SaveChangesAsync(ct);
            }
        }

        return OperationResult.Done("Signed out successfully");
    }

    public async Task<MeDto> MeAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();
        var user = await unitOfWork.Identity.GetWithRoleAsync(userId, ct)
            ?? throw new NotFoundException("User not found");

        var tenant = user.TenantId is { } tenantId ? await unitOfWork.Platform.FindAsync(tenantId, ct) : null;
        var employee = await unitOfWork.Organization.GetByUserIdAsync(user.Id, ct);
        var permissions = user.RoleId is { } roleId
            ? await unitOfWork.Identity.GetPermissionKeysAsync(roleId, ct)
            : [];
        var planName = tenant?.PlanId is { } planId
            ? (await unitOfWork.Platform.Plans.FindAsync(planId, ct))?.Name
            : null;

        return new MeDto(user.ToDto(), tenant?.ToSummary(planName), employee?.Id, permissions);
    }

    public async Task<OperationResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();
        var user = await unitOfWork.Identity.FindAsync(userId, ct)
            ?? throw new NotFoundException("User not found");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new AuthenticationException("Current password is incorrect");

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Password updated successfully");
    }

    public async Task<ForgotPasswordResponse> ForgotPasswordAsync(string email, CancellationToken ct = default)
    {
        var normalized = NormalizeEmail(email);
        var user = await unitOfWork.Identity.GetByEmailAsync(normalized, ct);

        if (user is null)
            return new ForgotPasswordResponse("If the account exists, a reset link has been sent", null);

        var token = tokenService.CreateOpaqueToken();
        await unitOfWork.Identity.PasswordResetTokens.AddAsync(new PasswordResetToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = clock.UtcNow.AddHours(1)
        }, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await emailSender.SendAsync(user.Email, "Reset your Crystal Workspace password",
            $"Use the following token to reset your password: {token}", ct);

        return new ForgotPasswordResponse("Password reset token generated", token);
    }

    public async Task<OperationResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var stored = await unitOfWork.Identity.PasswordResetTokens.Query()
            .FirstOrDefaultAsync(t => t.Token == request.Token, ct)
            ?? throw new AuthenticationException("Invalid password reset token");

        if (stored.UsedAt is not null || stored.ExpiresAt <= clock.UtcNow)
            throw new AuthenticationException("Password reset token has expired");

        var user = await unitOfWork.Identity.FindAsync(stored.UserId, ct)
            ?? throw new NotFoundException("User not found");

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = clock.UtcNow;
        stored.UsedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Password has been reset");
    }

    public async Task<OtpChallengeResponse> SendOtpAsync(string email, CancellationToken ct = default)
    {
        var normalized = NormalizeEmail(email);
        var user = await unitOfWork.Identity.GetByEmailAsync(normalized, ct)
            ?? throw new NotFoundException("User not found");

        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        user.OtpCode = code;
        user.OtpExpiresAt = clock.UtcNow.AddMinutes(10);
        await unitOfWork.SaveChangesAsync(ct);

        await emailSender.SendAsync(user.Email, "Your verification code", $"Your code is {code}", ct);

        return new OtpChallengeResponse("Verification code generated", code, user.OtpExpiresAt);
    }

    public async Task<OperationResult> VerifyOtpAsync(VerifyOtpRequest request, CancellationToken ct = default)
    {
        var normalized = NormalizeEmail(request.Email);
        var user = await unitOfWork.Identity.GetByEmailAsync(normalized, ct)
            ?? throw new NotFoundException("User not found");

        if (user.OtpCode is null || user.OtpExpiresAt is null)
            throw new BusinessRuleException("No verification code was requested for this account");

        if (user.OtpExpiresAt <= clock.UtcNow)
            throw new BusinessRuleException("Verification code has expired");

        if (!string.Equals(user.OtpCode, request.Code, StringComparison.Ordinal))
            throw new AuthenticationException("Invalid verification code");

        user.EmailVerified = true;
        user.OtpCode = null;
        user.OtpExpiresAt = null;
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Email verified successfully");
    }

    public async Task<IReadOnlyList<IpRuleDto>> ListIpRulesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var entries = await unitOfWork.Identity.IpAllowlist.Query()
            .ForTenant(tenantId)
            .OrderBy(e => e.IpAddress)
            .ToListAsync(ct);

        return entries.Select(e => e.ToDto()).ToList();
    }

    public async Task<IpRuleDto> CreateIpRuleAsync(CreateIpRuleRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (!IsValidIpOrCidr(request.IpAddress))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["ipAddress"] = ["Provide a valid IPv4/IPv6 address or CIDR range"]
            });

        var entry = new IpAllowlistEntry
        {
            TenantId = tenantId,
            IpAddress = request.IpAddress.Trim(),
            Label = request.Label,
            ExpiresAt = request.ExpiresAt
        };

        await unitOfWork.Identity.IpAllowlist.AddAsync(entry, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return entry.ToDto();
    }

    public async Task<OperationResult> DeleteIpRuleAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var entry = await unitOfWork.Identity.IpAllowlist.Query(false)
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct)
            ?? throw new NotFoundException("IP rule not found");

        unitOfWork.Identity.IpAllowlist.Remove(entry);
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done("IP rule removed");
    }

    // ------------------------------------------------------------ helpers

    private async Task<Dictionary<string, Role>> ProvisionRolesAsync(Guid tenantId, CancellationToken ct)
    {
        var permissionIds = await unitOfWork.Identity.Permissions.Query()
            .ToDictionaryAsync(p => p.Key, p => p.Id, ct);

        var roles = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase);

        foreach (var roleName in PermissionCatalog.DefaultTenantRoles)
        {
            var role = new Role
            {
                TenantId = tenantId,
                Name = roleName,
                Description = $"{roleName} role",
                IsSystem = true
            };
            await unitOfWork.Identity.Roles.AddAsync(role, ct);

            if (PermissionCatalog.RoleTemplates.TryGetValue(roleName, out var keys))
            {
                foreach (var key in keys.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (permissionIds.TryGetValue(key, out var permissionId))
                    {
                        await unitOfWork.Identity.RolePermissions.AddAsync(new RolePermission
                        {
                            RoleId = role.Id,
                            PermissionId = permissionId
                        }, ct);
                    }
                }
            }

            roles[roleName] = role;
        }

        return roles;
    }

    private async Task ProvisionWorkspaceDefaultsAsync(Guid tenantId, Guid ownerEmployeeId, string companyName, CancellationToken ct)
    {
        foreach (var name in new[] { "Fixed", "Retainer", "Internal" })
        {
            await unitOfWork.Projects.TypeOptions.AddAsync(new ProjectTypeOption
            {
                TenantId = tenantId,
                Name = name,
                NormalizedName = name.ToUpperInvariant()
            }, ct);
        }

        var leaveTypes = new (string Name, string Code, double Days, bool Paid)[]
        {
            ("Annual Leave", "ANN", 20, true),
            ("Sick Leave", "SICK", 10, true),
            ("Casual Leave", "CAS", 7, true),
            ("Unpaid Leave", "UNP", 5, false)
        };

        foreach (var (name, code, days, paid) in leaveTypes)
        {
            var type = new LeaveType
            {
                TenantId = tenantId,
                Name = name,
                Code = code,
                IsPaid = paid,
                RequiresApproval = true,
                CarryForward = code == "ANN"
            };
            await unitOfWork.Leaves.Types.AddAsync(type, ct);

            await unitOfWork.Leaves.Policies.AddAsync(new LeavePolicy
            {
                TenantId = tenantId,
                Name = $"{name} policy",
                LeaveTypeId = type.Id,
                AnnualEntitlement = days,
                AccrualFrequency = AccrualFrequency.Yearly,
                MaxCarryForwardDays = code == "ANN" ? 5 : 0,
                IsDefault = true
            }, ct);

            await unitOfWork.Leaves.Balances.AddAsync(new LeaveBalance
            {
                TenantId = tenantId,
                EmployeeId = ownerEmployeeId,
                LeaveTypeId = type.Id,
                Year = clock.UtcNow.Year,
                EntitledDays = days
            }, ct);
        }

        await unitOfWork.Attendance.Policies.AddAsync(new AttendancePolicy
        {
            TenantId = tenantId,
            Name = "Standard 9-6",
            WorkStartTime = new TimeOnly(9, 0),
            WorkEndTime = new TimeOnly(18, 0),
            GraceMinutes = 15,
            MinimumHours = 8,
            HalfDayHours = 4,
            WeekendDays = "Saturday,Sunday",
            AllowRemote = true,
            IsDefault = true
        }, ct);

        await unitOfWork.Communication.AddAsync(new Announcement
        {
            TenantId = tenantId,
            Title = $"Welcome to {companyName}",
            Body = "Your Crystal Workspace is ready. Invite your team, configure policies and start managing HR operations.",
            Audience = AnnouncementAudience.All,
            IsPublished = true,
            PublishedAt = clock.UtcNow,
            IsPinned = true
        }, ct);

        await unitOfWork.Communication.Notifications.AddAsync(new Notification
        {
            TenantId = tenantId,
            Title = "Workspace ready",
            Message = "Your workspace has been provisioned with default roles, leave types and policies.",
            Type = NotificationType.System
        }, ct);

        await unitOfWork.Expenses.Categories.AddAsync(new ExpenseCategory
        {
            TenantId = tenantId,
            Name = "Travel",
            Code = "TRAVEL",
            RequiresReceipt = true
        }, ct);

        await unitOfWork.Expenses.Categories.AddAsync(new ExpenseCategory
        {
            TenantId = tenantId,
            Name = "Meals",
            Code = "MEALS",
            RequiresReceipt = false,
            MaxAmountPerClaim = 100
        }, ct);
    }

    private async Task<AuthSessionDto> CreateSessionAsync(
        User user,
        Tenant? tenant,
        string roleName,
        IReadOnlyList<string> permissions,
        Guid? employeeId,
        string? planName,
        CancellationToken ct)
    {
        var tokens = tokenService.CreateTokens(user, tenant?.Id ?? Guid.Empty, roleName, permissions);

        await unitOfWork.Identity.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = tokens.RefreshToken,
            ExpiresAt = clock.UtcNow.Add(RefreshTokenLifetime),
            CreatedByIp = currentUser.IpAddress
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);

        return new AuthSessionDto(
            tokens.AccessToken,
            tokens.RefreshToken,
            tokens.ExpiresInSeconds,
            user.ToDto(),
            tenant?.ToSummary(planName),
            permissions,
            employeeId);
    }

    private async Task RecordFailedLoginAsync(User? user, string email, CancellationToken ct)
    {
        await unitOfWork.Identity.LoginAudits.AddAsync(new LoginAudit
        {
            TenantId = user?.TenantId,
            UserId = user?.Id,
            Email = email,
            IpAddress = currentUser.IpAddress,
            UserAgent = currentUser.IpAddress,
            Success = false,
            OccurredAt = clock.UtcNow
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);
    }

    private LoginAudit NewLoginAudit(User user, bool success) => new()
    {
        TenantId = user.TenantId,
        UserId = user.Id,
        Email = user.Email,
        IpAddress = currentUser.IpAddress,
        Success = success,
        OccurredAt = clock.UtcNow
    };

    private async Task<bool> IsIpAllowedAsync(Guid tenantId, string? ip, CancellationToken ct)
    {
        var rules = await unitOfWork.Identity.IpAllowlist.Query()
            .Where(e => e.TenantId == tenantId && e.IsActive && (e.ExpiresAt == null || e.ExpiresAt > clock.UtcNow))
            .ToListAsync(ct);

        if (rules.Count == 0)
            return true;

        if (string.IsNullOrWhiteSpace(ip))
            return false;

        return rules.Any(rule => Matches(rule.IpAddress, ip));
    }

    private static bool Matches(string rule, string ip)
    {
        rule = rule.Trim();
        ip = ip.Trim();

        if (rule.Contains('/'))
        {
            try
            {
                var parts = rule.Split('/', 2);
                var network = IPAddress.Parse(parts[0]);
                var prefix = int.Parse(parts[1]);
                var candidate = IPAddress.Parse(ip);

                if (network.AddressFamily != candidate.AddressFamily)
                    return false;

                var networkBytes = network.GetAddressBytes();
                var candidateBytes = candidate.GetAddressBytes();
                var bits = prefix;
                var fullBytes = bits / 8;
                var remainder = bits % 8;

                for (var i = 0; i < fullBytes; i++)
                {
                    if (networkBytes[i] != candidateBytes[i])
                        return false;
                }

                if (remainder == 0)
                    return true;

                var mask = (byte)(0xFF << (8 - remainder));
                return (networkBytes[fullBytes] & mask) == (candidateBytes[fullBytes] & mask);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (SocketException)
            {
                return false;
            }
        }

        if (rule.EndsWith('.'))
            return ip.StartsWith(rule, StringComparison.Ordinal);

        return string.Equals(rule, ip, StringComparison.OrdinalIgnoreCase)
               || (IPAddress.TryParse(rule, out var ruleIp) && IPAddress.TryParse(ip, out var candidateIp) && ruleIp.Equals(candidateIp));
    }

    private static bool IsValidIpOrCidr(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var candidate = value.Trim();

        if (!candidate.Contains('/'))
            return IPAddress.TryParse(candidate, out _);

        var parts = candidate.Split('/', 2);
        return IPAddress.TryParse(parts[0], out _) && int.TryParse(parts[1], out var prefix) && prefix is >= 0 and <= 128;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static (string FirstName, string LastName) SplitName(string fullName)
    {
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => ("Workspace", "Owner"),
            1 => (parts[0], "Owner"),
            _ => (parts[0], string.Join(' ', parts[1..]))
        };
    }
}
