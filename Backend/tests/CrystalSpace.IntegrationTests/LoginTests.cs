using System.Net;
using System.Text.Json;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class LoginTests(ApiFixture fixture)
{
    [Fact]
    public async Task Login_with_seeded_admin_issues_a_session()
    {
        var result = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/auth/login",
            new { email = "admin@acme.test", password = TestApi.Password });

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Success, result.Raw);

        var data = result.Data;
        Assert.False(string.IsNullOrWhiteSpace(ApiResult.GetString(data, "accessToken")));
        Assert.False(string.IsNullOrWhiteSpace(ApiResult.GetString(data, "refreshToken")));
        Assert.True(data.GetProperty("expiresIn").GetInt32() > 0);

        var permissions = data.GetProperty("permissions")
            .EnumerateArray()
            .Select(entry => entry.GetString())
            .ToArray();

        Assert.Contains("users.manage", permissions);
        Assert.Contains("roles.manage", permissions);

        Assert.Equal("admin@acme.test", ApiResult.GetString(data.GetProperty("user"), "email"));
        Assert.Equal("TenantAdmin", ApiResult.GetString(data.GetProperty("user"), "roleName"));
        Assert.Equal("acme", ApiResult.GetString(data.GetProperty("tenant"), "slug"));
    }

    [Fact]
    public async Task Login_with_unknown_email_is_rejected()
    {
        var result = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/auth/login",
            new { email = TestApi.UniqueEmail("ghost"), password = TestApi.Password });

        Assert.Equal(HttpStatusCode.Unauthorized, result.Status);
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Refresh_token_issues_a_new_access_token()
    {
        var login = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/auth/login",
            new { email = "manager@acme.test", password = TestApi.Password });

        Assert.Equal(HttpStatusCode.OK, login.Status);
        var refreshToken = ApiResult.GetString(login.Data, "refreshToken");

        var refresh = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/auth/refresh",
            new { refreshToken });

        Assert.Equal(HttpStatusCode.OK, refresh.Status);
        Assert.True(refresh.Success, refresh.Raw);

        var accessToken = ApiResult.GetString(refresh.Data, "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(accessToken));
        Assert.NotEqual(ApiResult.GetString(login.Data, "accessToken"), accessToken);
    }

    [Fact]
    public async Task Me_returns_the_authenticated_user_and_permissions()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var me = await TestApi.GetAsync(fixture.Client, "/api/v1/auth/me", token);

        Assert.Equal(HttpStatusCode.OK, me.Status);
        Assert.True(me.Success, me.Raw);

        Assert.Equal("hr@acme.test", ApiResult.GetString(me.Data.GetProperty("user"), "email"));
        Assert.Equal(JsonValueKind.Array, me.Data.GetProperty("permissions").ValueKind);
        Assert.True(me.Data.GetProperty("permissions").GetArrayLength() > 0);
    }
}
