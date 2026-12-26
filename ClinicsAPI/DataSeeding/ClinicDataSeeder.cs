using ClinicsAPI.Contexts;
using ClinicsAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicsAPI.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filepath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromjson<Clinic>(filepath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation("Seeding :{Count} clinics ", clinics.Count);

            }
            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            }


        }

        private static List<T> LoadFromjson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];

        }
    }
}