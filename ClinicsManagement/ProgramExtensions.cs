using ClinicsManagement.Contexts;
using ClinicsManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicsManagement;

public static class ProgramExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        
        var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
        if(pendingMigrations.Count > 0)
        {
            logger.LogInformation($"Applying {pendingMigrations.Count} pending migrations: {string.Join(", ", pendingMigrations)}");
            await dbContext.Database.MigrateAsync();
        }

        var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
        await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger, CancellationToken.None);

    }
}
