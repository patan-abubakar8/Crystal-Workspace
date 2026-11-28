using System.Net;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class PermissionTests(ApiFixture fixture)
{
    [Fact]
    public async Task Employee_cannot_create_users()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var result = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/users",
            new
            {
                email = TestApi.UniqueEmail("forbidden"),
                password = "Test@1234",
                firstName = "Not",
                lastName = "Allowed",
                roleName = "Employee"
            },
            token);

        Assert.Equal(HttpStatusCode.Forbidden, result.Status);
        Assert.False(result.Success);
        Assert.Contains("users.manage", result.Message);
    }

    [Fact]
    public async Task Employee_cannot_manage_roles()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var result = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/users/roles",
            new { name = "ShadowAdmin", description = "should never exist" },
            token);

        Assert.Equal(HttpStatusCode.Forbidden, result.Status);
        Assert.Contains("roles.manage", result.Message);
    }

    [Fact]
    public async Task Employee_can_still_read_the_directory_they_are_granted()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var employees = await TestApi.GetAsync(fixture.Client, "/api/v1/employees?page=1&pageSize=5", token);
        var departments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", token);

        Assert.Equal(HttpStatusCode.OK, employees.Status);
        Assert.Equal(HttpStatusCode.OK, departments.Status);
        Assert.True(employees.Data.GetProperty("totalCount").GetInt32() > 0);
    }

    [Fact]
    public async Task Anonymous_calls_are_rejected_with_401()
    {
        var result = await TestApi.GetAsync(fixture.Client, "/api/v1/users");

        Assert.Equal(HttpStatusCode.Unauthorized, result.Status);
    }

    [Fact]
    public async Task Tenant_admin_can_list_users()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var result = await TestApi.GetAsync(fixture.Client, "/api/v1/users?page=1&pageSize=10", token);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Data.GetProperty("totalCount").GetInt32() > 0);
    }

    [Fact]
    public async Task Permission_check_rejects_a_role_that_lacks_the_key()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "manager@acme.test");

        var result = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/users",
            new
            {
                email = TestApi.UniqueEmail("manager"),
                password = "Test@1234",
                firstName = "Manager",
                lastName = "Attempt",
                roleName = "Employee"
            },
            token);

        Assert.Equal(HttpStatusCode.Forbidden, result.Status);
        Assert.Contains("users.manage", result.Message);
    }
}
