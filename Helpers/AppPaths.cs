using System.IO;
using System.Windows;

namespace LineupForge.Helpers;

public static class AppPaths
{
    public static string RootFolder
    {
        get
        {
            DirectoryInfo? current =
                new(AppContext.BaseDirectory);

            while (current != null)
            {
                if (Directory.Exists(
                        Path.Combine(current.FullName, "Database")) &&
                    Directory.Exists(
                        Path.Combine(current.FullName, "Assets")))
                {
                    return current.FullName;
                }

                current = current.Parent;
            }

            return AppContext.BaseDirectory;
        }
    }
    public static string AssetsFolder =>
        Path.Combine(RootFolder, "Assets");
    public static string MapsFolder =>
    Path.Combine(AssetsFolder, "Maps");
    public static string AgentsFolder =>
        Path.Combine(AssetsFolder, "Agents");
    public static string LineupsFolder =>
        Path.Combine(AssetsFolder, "Lineups");

    public static string DatabaseFolder =>
        Path.Combine(RootFolder, "Database");
    public static string MapsJson =>
        Path.Combine(DatabaseFolder, "maps.json");
    public static string AgentsJson =>
        Path.Combine(DatabaseFolder, "agents.json");
    public static string LineupsJson =>
        Path.Combine(DatabaseFolder, "lineups.json");

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(DatabaseFolder);

        Directory.CreateDirectory(AssetsFolder);
        Directory.CreateDirectory(MapsFolder);
        Directory.CreateDirectory(AgentsFolder);

        Directory.CreateDirectory(LineupsFolder);

        if (!File.Exists(LineupsJson))
            File.WriteAllText(LineupsJson, "{\"Lineups\":[]}");
    }


}
