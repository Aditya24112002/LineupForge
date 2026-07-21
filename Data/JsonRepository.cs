using System.Text.Json;
using System.IO;
using LineupForge.Models;
using LineupForge.Helpers;

namespace LineupForge.Data;

public static class JsonRepository
{
    public static MapsFileModel LoadMaps()
    {
        if (!File.Exists(AppPaths.MapsJson))
            return new MapsFileModel();

        string json =
            File.ReadAllText(AppPaths.MapsJson);

        return JsonSerializer.Deserialize<MapsFileModel>(json)
               ?? new MapsFileModel();
    }

    public static void SaveMaps(
    MapsFileModel maps)
    {
        string json =
            JsonSerializer.Serialize(
                maps,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

        File.WriteAllText(
            AppPaths.MapsJson,
            json);
    }
    public static AgentsFileModel LoadAgents()
    {
        if (!File.Exists(AppPaths.AgentsJson))
            return new AgentsFileModel();

        string json =
            File.ReadAllText(AppPaths.AgentsJson);

        return JsonSerializer.Deserialize<AgentsFileModel>(json)
               ?? new AgentsFileModel();
    }

    public static void SaveAgents(
    AgentsFileModel agents)
    {
        string json =
            JsonSerializer.Serialize(
                agents,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

        File.WriteAllText(
            AppPaths.AgentsJson,
            json);
    }

    public static LineupsFileModel LoadLineups()
    {
        if (!File.Exists(AppPaths.LineupsJson))
            return new LineupsFileModel();

        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(AppPaths.LineupsJson));
        if (!document.RootElement.TryGetProperty("Lineups", out JsonElement lineups) ||
            lineups.ValueKind != JsonValueKind.Array)
            return new LineupsFileModel();

        LineupsFileModel result = new();
        foreach (JsonElement item in lineups.EnumerateArray())
        {
            result.Lineups.Add(new LineupDataModel
            {
                MapId = GetString(item, "MapId"),
                AgentId = GetString(item, "AgentId"),
                Site = GetString(item, "Site", "SiteId"),
                EndLocation = GetString(item, "EndLocation", "EndLocationId"),
                StartLocation = GetString(item, "StartLocation", "StartLocationId"),
                ImageFile = GetString(item, "ImageFile"),
                Description = GetString(item, "Description")
            });
        }

        return result;
    }

    public static void SaveLineups(LineupsFileModel lineups)
    {
        string json = JsonSerializer.Serialize(lineups, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(AppPaths.LineupsJson, json);
    }

    private static string GetString(JsonElement item, string propertyName, string? legacyPropertyName = null)
    {
        if (item.TryGetProperty(propertyName, out JsonElement property) &&
            property.ValueKind == JsonValueKind.String)
            return property.GetString() ?? "";

        if (legacyPropertyName is not null &&
            item.TryGetProperty(legacyPropertyName, out property) &&
            property.ValueKind == JsonValueKind.String)
            return property.GetString() ?? "";

        return "";
    }
}
