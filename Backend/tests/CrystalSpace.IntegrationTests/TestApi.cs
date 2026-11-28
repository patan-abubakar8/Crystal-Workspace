using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace CrystalSpace.IntegrationTests;

/// <summary>A parsed <c>{ success, data, message, errors }</c> envelope plus its status code.</summary>
internal sealed class ApiResult
{
    private ApiResult(HttpStatusCode status, string raw, JsonElement root)
    {
        Status = status;
        Raw = raw;
        Root = root;
    }

    public HttpStatusCode Status { get; }

    public string Raw { get; }

    public JsonElement Root { get; }

    public bool Success =>
        Root.ValueKind == JsonValueKind.Object &&
        Root.TryGetProperty("success", out var success) &&
        success.ValueKind == JsonValueKind.True;

    public JsonElement Data =>
        Root.ValueKind == JsonValueKind.Object && Root.TryGetProperty("data", out var data) ? data : default;

    public string? Message => GetString(Root, "message");

    public static async Task<ApiResult> ReadAsync(HttpResponseMessage response)
    {
        var raw = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(raw))
            return new ApiResult(response.StatusCode, raw, default);

        using var document = JsonDocument.Parse(raw);
        return new ApiResult(response.StatusCode, raw, document.RootElement.Clone());
    }

    public static string? GetString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(property, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}

internal static class TestApi
{
    public const string Password = "Admin@123";

    public static string UniqueEmail(string prefix) =>
        $"{prefix}-{Guid.NewGuid():N}@integration.test";

    public static Task<ApiResult> GetAsync(HttpClient client, string url, string? token = null) =>
        SendAsync(client, HttpMethod.Get, url, null, token);

    public static Task<ApiResult> PostAsync(HttpClient client, string url, object? body, string? token = null) =>
        SendAsync(client, HttpMethod.Post, url, body, token);

    public static Task<ApiResult> PutAsync(HttpClient client, string url, object? body, string? token = null) =>
        SendAsync(client, HttpMethod.Put, url, body, token);

    public static async Task<ApiResult> SendAsync(
        HttpClient client,
        HttpMethod method,
        string url,
        object? body,
        string? token = null)
    {
        using var request = new HttpRequestMessage(method, url);

        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (body is not null)
            request.Content = JsonContent.Create(body);

        using var response = await client.SendAsync(request);
        return await ApiResult.ReadAsync(response);
    }

    /// <summary>Signs in and returns the access token, failing the test when the session is not issued.</summary>
    public static async Task<string> LoginAsync(HttpClient client, string email, string password = Password)
    {
        var result = await PostAsync(client, "/api/v1/auth/login", new { email, password });

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Success, $"Login failed: {result.Raw}");

        var token = ApiResult.GetString(result.Data, "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));

        return token!;
    }

    public static async Task<Guid> LoginForUserIdAsync(HttpClient client, string email, string password = Password)
    {
        var result = await PostAsync(client, "/api/v1/auth/login", new { email, password });

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Success, $"Login failed: {result.Raw}");

        return result.Data.GetProperty("user").GetProperty("id").GetGuid();
    }
}
