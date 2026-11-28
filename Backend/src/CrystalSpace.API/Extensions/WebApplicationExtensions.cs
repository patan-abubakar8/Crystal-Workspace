using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Api.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>Applies pending EF migrations and seeds reference/demo data.</summary>
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();

        try
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var seeder = services.GetRequiredService<DatabaseSeeder>();
            await seeder.SeedAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database migration or seeding failed");
            throw;
        }
    }
}
