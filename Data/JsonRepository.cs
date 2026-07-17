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
}