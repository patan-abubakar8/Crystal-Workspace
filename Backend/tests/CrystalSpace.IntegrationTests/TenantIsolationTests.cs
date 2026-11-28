using System.Net;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class TenantIsolationTests(ApiFixture fixture)
{
    private sealed record RegisteredTenant(string Token, Guid UserId, Guid TenantId, Guid DepartmentId, string Email, string Slug);

    private async Task<RegisteredTenant> RegisterTenantAsync(string label)
    {
        var unique = Guid.NewGuid().ToString("N")[..10];
        var slug = $"itest-{label}-{unique}";
        var email = $"owner-{unique}@isolation.test";

        var result = await TestApi.PostAsync(fixture.Client, "/api/v1/auth/register-tenant", new
        {
            companyName = $"Isolation {label} {unique}",
            slug,
            ownerName = "Isolation Owner",
            email,
            password = "Iso@12345"
        });

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Success, result.Raw);

        var data = result.Data;
        var token = ApiResult.GetString(data, "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));

        var departments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", token);
        Assert.Equal(HttpStatusCode.OK, departments.Status);
        var departmentId = departments.Data.EnumerateArray().First().GetProperty("id").GetGuid();

        return new RegisteredTenant(
            token!,
            data.GetProperty("user").GetProperty("id").GetGuid(),
            data.GetProperty("tenant").GetProperty("id").GetGuid(),
            departmentId,
            email,
            slug);
    }

    [Fact]
    public async Task Tenant_admin_cannot_read_a_user_from_another_tenant()
    {
        var other = await RegisterTenantAsync("a");
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var result = await TestApi.GetAsync(fixture.Client, $"/api/v1/users/{other.UserId}", adminToken);

        Assert.Equal(HttpStatusCode.NotFound, result.Status);
        Assert.DoesNotContain(other.Email, result.Raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task User_lists_never_leak_across_tenants()
    {
        var other = await RegisterTenantAsync("b");
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var acmeUsers = await TestApi.GetAsync(fixture.Client, "/api/v1/users?page=1&pageSize=200", adminToken);
        Assert.Equal(HttpStatusCode.OK, acmeUsers.Status);
        Assert.DoesNotContain(other.Email, acmeUsers.Raw, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("admin@acme.test", acmeUsers.Raw, StringComparison.OrdinalIgnoreCase);

        var otherUsers = await TestApi.GetAsync(fixture.Client, "/api/v1/users?page=1&pageSize=200", other.Token);
        Assert.Equal(HttpStatusCode.OK, otherUsers.Status);
        Assert.Contains(other.Email, otherUsers.Raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("@acme.test", otherUsers.Raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Employees_and_departments_are_scoped_to_the_calling_tenant()
    {
        var other = await RegisterTenantAsync("c");
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var otherEmployees = await TestApi.GetAsync(fixture.Client, "/api/v1/employees?page=1&pageSize=200", other.Token);
        Assert.Equal(HttpStatusCode.OK, otherEmployees.Status);
        Assert.DoesNotContain("@acme.test", otherEmployees.Raw, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(other.Email, otherEmployees.Raw, StringComparison.OrdinalIgnoreCase);

        var acmeDepartments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", adminToken);
        var otherDepartments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", other.Token);
        Assert.Equal(HttpStatusCode.OK, acmeDepartments.Status);
        Assert.Equal(HttpStatusCode.OK, otherDepartments.Status);

        var acmeDepartmentIds = acmeDepartments.Data.EnumerateArray()
            .Select(entry => entry.GetProperty("id").GetGuid())
            .ToHashSet();
        var otherDepartmentIds = otherDepartments.Data.EnumerateArray()
            .Select(entry => entry.GetProperty("id").GetGuid())
            .ToArray();

        Assert.NotEmpty(otherDepartmentIds);
        Assert.DoesNotContain(otherDepartmentIds, id => acmeDepartmentIds.Contains(id));
    }

    [Fact]
    public async Task Tenant_admin_cannot_read_a_department_from_another_tenant()
    {
        var other = await RegisterTenantAsync("d");
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var result = await TestApi.GetAsync(
            fixture.Client,
            $"/api/v1/organization/departments/{other.DepartmentId}",
            adminToken);

        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }
}
