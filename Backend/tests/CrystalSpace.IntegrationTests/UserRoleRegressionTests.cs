using System.Net;
using Xunit;

namespace CrystalSpace.IntegrationTests;

/// <summary>
/// Regression cover for the create-user crash: a role resolved with <c>AsNoTracking</c> was
/// re-attached through the <c>Role</c> navigation, so EF inserted a second row with the same
/// primary key and Postgres raised <c>23505 duplicate key value violates PK_Roles</c>.
/// </summary>
[Collection(ApiCollection.Name)]
public sealed class UserRoleRegressionTests(ApiFixture fixture)
{
    private static async Task<int> CountRolesNamedAsync(HttpClient client, string token, string roleName)
    {
        var roles = await TestApi.GetAsync(client, "/api/v1/users/roles", token);
        Assert.Equal(HttpStatusCode.OK, roles.Status);

        return roles.Data.EnumerateArray()
            .Count(role => string.Equals(ApiResult.GetString(role, "name"), roleName, StringComparison.Ordinal));
    }

    private static async Task<Guid> RoleIdAsync(HttpClient client, string token, string roleName)
    {
        var roles = await TestApi.GetAsync(client, "/api/v1/users/roles", token);
        Assert.Equal(HttpStatusCode.OK, roles.Status);

        var role = roles.Data.EnumerateArray()
            .FirstOrDefault(entry => string.Equals(ApiResult.GetString(entry, "name"), roleName, StringComparison.Ordinal));

        Assert.NotEqual(default, role);
        return role.GetProperty("id").GetGuid();
    }

    private static Task<ApiResult> CreateUserAsync(
        HttpClient client,
        string token,
        string email,
        string? roleName = "Employee",
        Guid? roleId = null) =>
        TestApi.PostAsync(client, "/api/v1/users", new
        {
            email,
            password = "Test@1234",
            firstName = "Regression",
            lastName = "User",
            roleName,
            roleId
        }, token);

    [Fact]
    public async Task Create_user_with_role_name_resolves_the_existing_role()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var rolesBefore = await CountRolesNamedAsync(fixture.Client, token, "Employee");
        var email = TestApi.UniqueEmail("role-name");

        var created = await CreateUserAsync(fixture.Client, token, email);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);
        Assert.Equal(email, ApiResult.GetString(created.Data, "email"));
        Assert.Equal("Employee", ApiResult.GetString(created.Data, "roleName"));
        Assert.NotEqual(Guid.Empty, created.Data.GetProperty("roleId").GetGuid());

        // The regression inserted a duplicate role row (or failed outright); the role count must not move.
        Assert.Equal(rolesBefore, await CountRolesNamedAsync(fixture.Client, token, "Employee"));
    }

    [Fact]
    public async Task Create_user_twice_with_the_same_email_conflicts()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var email = TestApi.UniqueEmail("duplicate");

        var first = await CreateUserAsync(fixture.Client, token, email);
        Assert.Equal(HttpStatusCode.OK, first.Status);

        var second = await CreateUserAsync(fixture.Client, token, email);
        Assert.Equal(HttpStatusCode.Conflict, second.Status);
        Assert.False(second.Success);
    }

    [Fact]
    public async Task Change_user_role_returns_the_new_role()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var email = TestApi.UniqueEmail("role-change");

        var created = await CreateUserAsync(fixture.Client, token, email);
        Assert.Equal(HttpStatusCode.OK, created.Status);
        var userId = created.Data.GetProperty("id").GetGuid();

        var managerRoleId = await RoleIdAsync(fixture.Client, token, "Manager");

        var updated = await TestApi.PutAsync(
            fixture.Client,
            $"/api/v1/users/{userId}/role",
            new { roleId = managerRoleId },
            token);

        Assert.Equal(HttpStatusCode.OK, updated.Status);
        Assert.True(updated.Success, updated.Raw);
        Assert.Equal("Manager", ApiResult.GetString(updated.Data, "roleName"));
        Assert.Equal(managerRoleId, updated.Data.GetProperty("roleId").GetGuid());
    }

    [Fact]
    public async Task Created_user_can_sign_in_with_the_requested_role()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var email = TestApi.UniqueEmail("signin");

        var created = await CreateUserAsync(fixture.Client, token, email);
        Assert.Equal(HttpStatusCode.OK, created.Status);

        var session = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/auth/login",
            new { email, password = "Test@1234" });

        Assert.Equal(HttpStatusCode.OK, session.Status);
        Assert.True(session.Success, session.Raw);
        Assert.Equal("Employee", ApiResult.GetString(session.Data.GetProperty("user"), "roleName"));
        Assert.Equal("acme", ApiResult.GetString(session.Data.GetProperty("tenant"), "slug"));
    }
}
