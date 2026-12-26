using ClinicsAPI.Contexts;
using ClinicsAPI.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicsAPI
{
    public static class ProgramExtension
    {
public static async Task MigratteAndSeedAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var Pending = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (Pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} Pending Migration", Pending.Count);
                await dbcontext.Database.MigrateAsync();

            }
            var filepath = Path.Combine(app.Environment.ContentRootPath, "Data Seeding", "Files");

            await ClinicDataSeeder.SeedAsync(dbcontext , filepath , logger);

        }

    }
}
