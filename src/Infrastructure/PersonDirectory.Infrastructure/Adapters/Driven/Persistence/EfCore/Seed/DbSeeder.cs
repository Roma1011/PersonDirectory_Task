using PersonDirectory.Core.Domain.Entities.City;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Seed;

internal static class DbSeeder
{
    private const string CitySeedResourceName = "PersonDirectory.Infrastructure.Seed.Cities.seed.json";

    public static void Seed(AppDbContext ctx)
    {
        if (!ctx.Cities.Any())
        {
            var cityNames = ReadCitySeed();
            ctx.Cities.AddRange(cityNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(name => new City(name)));
            ctx.SaveChanges();
        }
    }

    private static IReadOnlyList<string> ReadCitySeed()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(CitySeedResourceName)
            ?? throw new InvalidOperationException($"Embedded city seed '{CitySeedResourceName}' was not found.");
        using var reader = new StreamReader(stream);
        var json = reader.ReadToEnd();

        var seed = JsonSerializer.Deserialize<CitySeedData>(json)
            ?? throw new InvalidOperationException("City seed JSON could not be deserialized.");

        return seed.Cities ?? throw new InvalidOperationException("City seed JSON must contain a non-null 'cities' array.");
    }

    private sealed class CitySeedData
    {
        [JsonPropertyName("cities")]
        public IReadOnlyList<string>? Cities { get; init; }
    }
}
