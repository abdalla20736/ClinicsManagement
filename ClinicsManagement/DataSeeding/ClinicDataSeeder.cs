using ClinicsManagement.Contexts;
using ClinicsManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicsManagement.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(ClinicDbContext context, string filesPath, ILogger logger, CancellationToken cancellationToken)
    {
        if(!await context.Clinics.AnyAsync())
        {
            var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
            context.Clinics.AddRange(clinics);
            logger.LogInformation($"Seeding {clinics.Count} clinics");
           
        }

        if (!await context.Patients.AnyAsync())
        {
            var patients = LoadFromJson<Patient>(filesPath, "patients.json");
            context.Patients.AddRange(patients);
            logger.LogInformation($"Seeding {patients.Count} patients");

        }

        if (context.ChangeTracker.HasChanges())
            await context.SaveChangesAsync(cancellationToken);
        
    }

    private static List<T> LoadFromJson<T>(string folderPath, string fileName)
    {
        var filePath = Path.Combine(folderPath, fileName);
        if(!File.Exists(filePath))
        {
            throw new FileNotFoundException("Seeding file not found", filePath);
        }

        var json = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
    }

}
