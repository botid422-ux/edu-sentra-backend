using Microsoft.EntityFrameworkCore;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.ReferenceData.Models.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SchoolManagement.Infrastructure.Persistence.Seeders
{
    public static class LocationSeeder
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static async Task SeedLocationsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            var filePath = ResolveLocationJsonPath();
            if (filePath is null)
            {
                return;
            }

            await using var stream = File.OpenRead(filePath);
            var seedData = await JsonSerializer.DeserializeAsync<LocationSeedRoot>(
                stream,
                JsonOptions,
                cancellationToken);
            if (seedData?.Provinces is null || seedData.Provinces.Count == 0)
            {
                return;
            }

            var jsonChanged = false;

            if (EnsureDbIds(seedData))
            {
                jsonChanged = true;
            }

            var countryName = string.IsNullOrWhiteSpace(seedData.Country) ? "Nepal" : seedData.Country.Trim();
            var countryId = seedData.DbId!.Trim();

            if (!string.Equals(seedData.DbId, countryId, StringComparison.Ordinal))
            {
                seedData.DbId = countryId;
                jsonChanged = true;
            }

            var country = await dbContext.Countries
                .FirstOrDefaultAsync(x => x.Id == countryId, cancellationToken);

            if (country is null)
            {
                country = new Country
                {
                    Id = countryId,
                    Name = countryName,
                    IsoCode = "NP",
                    IsActive = true
                };

                dbContext.Countries.Add(country);
            }
            else
            {
                var updateCountry = false;

                if (!string.Equals(country.Name, countryName, StringComparison.Ordinal))
                {
                    country.Name = countryName;
                    updateCountry = true;
                }

                if (string.IsNullOrWhiteSpace(country.IsoCode))
                {
                    country.IsoCode = "NP";
                    updateCountry = true;
                }

                if (!country.IsActive)
                {
                    country.IsActive = true;
                    updateCountry = true;
                }

                if (updateCountry)
                {
                    dbContext.Countries.Update(country);
                }
            }

            var provinceSeedItems = seedData.Provinces
                .Where(x => !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.DbId))
                .ToList();

            var stateSeedIds = provinceSeedItems
                .Select(x => x.DbId!.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

            var existingStates = await dbContext.States
                .Where(x => stateSeedIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            var statesById = existingStates
                .ToDictionary(x => x.Id, x => x, StringComparer.Ordinal);

            var stateByProvinceId = new Dictionary<string, State>(StringComparer.OrdinalIgnoreCase);

            foreach (var province in provinceSeedItems)
            {
                var stateId = province.DbId.Trim();
                if (!string.Equals(province.DbId, stateId, StringComparison.Ordinal))
                {
                    province.DbId = stateId;
                    jsonChanged = true;
                }

                var stateName = province.Name.Trim();
                var stateCode = string.IsNullOrWhiteSpace(province.Id) ? null : province.Id.Trim();

                if (!statesById.TryGetValue(stateId, out var state))
                {
                    state = new State
                    {
                        Id = stateId,
                        CountryId = country.Id,
                        Name = stateName,
                        Code = stateCode,
                        IsActive = true
                    };

                    dbContext.States.Add(state);
                    statesById[stateId] = state;
                }
                else
                {
                    var updateState = false;

                    if (!string.Equals(state.Name, stateName, StringComparison.Ordinal))
                    {
                        state.Name = stateName;
                        updateState = true;
                    }

                    if (!string.Equals(state.Code, stateCode, StringComparison.OrdinalIgnoreCase))
                    {
                        state.Code = stateCode;
                        updateState = true;
                    }

                    if (!string.Equals(state.CountryId, country.Id, StringComparison.Ordinal))
                    {
                        state.CountryId = country.Id;
                        updateState = true;
                    }

                    if (!state.IsActive)
                    {
                        state.IsActive = true;
                        updateState = true;
                    }

                    if (updateState)
                    {
                        dbContext.States.Update(state);
                    }
                }

                if (!string.IsNullOrWhiteSpace(province.Id))
                {
                    stateByProvinceId[province.Id.Trim()] = state;
                }
            }

            var municipalitySeeds = new List<(ProvinceSeed Province, DistrictSeed District, MunicipalitySeed Municipality, State State)>();
            foreach (var province in provinceSeedItems)
            {
                if (string.IsNullOrWhiteSpace(province.Id) || !stateByProvinceId.TryGetValue(province.Id.Trim(), out var state))
                {
                    continue;
                }

                foreach (var district in province.Districts)
                {
                    foreach (var municipality in district.Municipalities)
                    {
                        if (string.IsNullOrWhiteSpace(municipality.Name) || string.IsNullOrWhiteSpace(municipality.DbId))
                        {
                            continue;
                        }

                        municipalitySeeds.Add((province, district, municipality, state));
                    }
                }
            }

            var citySeedIds = municipalitySeeds
                .Select(x => x.Municipality.DbId!.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

            var existingCities = await dbContext.Cities
                .Where(x => citySeedIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            var citiesById = existingCities
                .ToDictionary(x => x.Id, x => x, StringComparer.Ordinal);

            foreach (var (province, district, municipality, state) in municipalitySeeds)
            {
                var cityId = municipality.DbId!.Trim();
                if (!string.Equals(municipality.DbId, cityId, StringComparison.Ordinal))
                {
                    municipality.DbId = cityId;
                    jsonChanged = true;
                }

                var cityName = municipality.Name.Trim();
                var citySeedKey = BuildMunicipalitySeedKey(province.Id, district.Id, municipality.Id);

                if (!citiesById.TryGetValue(cityId, out var city))
                {
                    city = new City
                    {
                        Id = cityId,
                        StateId = state.Id,
                        Name = cityName,
                        CreatedByUserId = citySeedKey,
                        IsActive = true
                    };

                    dbContext.Cities.Add(city);
                    citiesById[cityId] = city;
                }
                else
                {
                    var updateCity = false;

                    if (!string.Equals(city.Name, cityName, StringComparison.Ordinal))
                    {
                        city.Name = cityName;
                        updateCity = true;
                    }

                    if (!string.Equals(city.StateId, state.Id, StringComparison.Ordinal))
                    {
                        city.StateId = state.Id;
                        updateCity = true;
                    }

                    if (!string.Equals(city.CreatedByUserId, citySeedKey, StringComparison.Ordinal))
                    {
                        city.CreatedByUserId = citySeedKey;
                        updateCity = true;
                    }

                    if (!city.IsActive)
                    {
                        city.IsActive = true;
                        updateCity = true;
                    }

                    if (updateCity)
                    {
                        dbContext.Cities.Update(city);
                    }
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            if (jsonChanged)
            {
                var updatedJson = JsonSerializer.Serialize(seedData, JsonOptions);
                await File.WriteAllTextAsync(filePath, updatedJson, cancellationToken);
            }
        }

        private static string? ResolveLocationJsonPath()
        {
            var candidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "Infrastructure", "Persistence", "Seeders", "location.json"),
                Path.Combine(AppContext.BaseDirectory, "Infrastructure", "Persistence", "Seeders", "location.json"),
                Path.Combine(AppContext.BaseDirectory, "location.json"),
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Infrastructure", "Persistence", "Seeders", "location.json"))
            };

            return candidates.FirstOrDefault(File.Exists);
        }

        private static string BuildMunicipalitySeedKey(string provinceId, string districtId, string municipalityId)
            => $"loc:{(provinceId ?? string.Empty).Trim()}:{(districtId ?? string.Empty).Trim()}:{(municipalityId ?? string.Empty).Trim()}";

        private static bool EnsureDbIds(LocationSeedRoot seedData)
        {
            var changed = false;

            if (string.IsNullOrWhiteSpace(seedData.DbId))
            {
                seedData.DbId = Guid.NewGuid().ToString();
                changed = true;
            }

            foreach (var province in seedData.Provinces)
            {
                if (string.IsNullOrWhiteSpace(province.DbId))
                {
                    province.DbId = Guid.NewGuid().ToString();
                    changed = true;
                }

                foreach (var district in province.Districts)
                {
                    foreach (var municipality in district.Municipalities)
                    {
                        if (string.IsNullOrWhiteSpace(municipality.DbId))
                        {
                            municipality.DbId = Guid.NewGuid().ToString();
                            changed = true;
                        }
                    }
                }
            }

            return changed;
        }

        private sealed class LocationSeedRoot
        {
            public string Country { get; set; } = string.Empty;

            [JsonPropertyName("dbId")]
            public string? DbId { get; set; }

            public List<ProvinceSeed> Provinces { get; set; } = [];
        }

        private sealed class ProvinceSeed
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("dbId")]
            public string? DbId { get; set; }

            public List<DistrictSeed> Districts { get; set; } = [];
        }

        private sealed class DistrictSeed
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public List<MunicipalitySeed> Municipalities { get; set; } = [];
        }

        private sealed class MunicipalitySeed
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;

            [JsonPropertyName("dbId")]
            public string? DbId { get; set; }
        }
    }
}