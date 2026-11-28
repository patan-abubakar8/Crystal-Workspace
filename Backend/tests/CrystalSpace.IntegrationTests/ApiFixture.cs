using CrystalSpace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CrystalSpace.IntegrationTests;

/// <summary>
/// Boots the real API (same pipeline, filters, auth and EF Core provider as production)
/// against a dedicated Postgres database so every test exercises Npgsql, not an in-memory stub.
/// </summary>
public sealed class CrystalSpaceApiFactory : WebApplicationFactory<Program>
{
    // Local development Postgres instance (same credentials as appsettings.json).
    private const string PostgresServer = "Host=localhost;Port=5432;Username=postgres;Password=Abu@king8";

    public const string TestDatabase = "crystal_workspace_tests";
    public const string TestConnectionString = $"{PostgresServer};Database={TestDatabase}";
    public const string TestJwtSecret = "integration-tests-only-jwt-secret-key-please-change";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = TestConnectionString,
                ["Jwt:Secret"] = TestJwtSecret,
                ["Jwt:Issuer"] = "crystal-space",
                ["Jwt:Audience"] = "crystal-space-api",
                // The suite signs in several times per run; the production limit of 20/min is irrelevant here.
                ["RateLimiting:AuthPermitLimit"] = "500"
            }));
    }

    /// <summary>Drops the test database so each run migrates and seeds from an empty schema.</summary>
    public async Task DropTestDatabaseAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestConnectionString)
            .Options;

        await using var context = new ApplicationDbContext(options);
        await context.Database.EnsureDeletedAsync();
    }
}

/// <summary>Shared host + HTTP client for the whole suite (tests run sequentially).</summary>
public sealed class ApiFixture : IAsyncLifetime
{
    public CrystalSpaceApiFactory Factory { get; } = new();

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        ApplyTestSettings();
        await Factory.DropTestDatabaseAsync();

        // Starts the host: applies migrations and seeds the demo workspace.
        Client = Factory.CreateClient();
    }

    /// <summary>
    /// Program.cs reads its JWT and connection settings while the entry point runs, before any
    /// WebApplicationFactory configuration callback is applied, so the overrides must be visible
    /// to <see cref="WebApplicationBuilder"/> from the environment.
    /// </summary>
    private static void ApplyTestSettings()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", CrystalSpaceApiFactory.TestConnectionString);
        Environment.SetEnvironmentVariable("Jwt__Secret", CrystalSpaceApiFactory.TestJwtSecret);
        Environment.SetEnvironmentVariable("Jwt__Issuer", "crystal-space");
        Environment.SetEnvironmentVariable("Jwt__Audience", "crystal-space-api");
        Environment.SetEnvironmentVariable("RateLimiting__AuthPermitLimit", "500");
    }

    public Task DisposeAsync()
    {
        Client.Dispose();
        Factory.Dispose();
        return Task.CompletedTask;
    }
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFixture>
{
    public const string Name = "api";
}
