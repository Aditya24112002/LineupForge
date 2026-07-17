using LineupForge.Models;

namespace LineupForge.Data;

public static class LineupData
{
    public static List<MapSiteData> GetSites(
    string mapName)
    {
        return Maps.TryGetValue(mapName,out var sites) ? sites: [];
    }

    public static MapSiteData? GetSite(
    string mapName,
    string siteName)
    {
        return GetSites(mapName)
            .FirstOrDefault(
                x => x.Name == siteName);
    }

    public static readonly Dictionary<string, List<MapSiteData>> Maps =
    new()
    {
        {
            "Ascent",
            [
                new()
                {
                    Name = "A",
                    EndLocations =
                    [
                        new()
                        {
                            Name = "Generator",
                            StartLocations =
                            [
                                "A Main",
                                "Tree",
                                "Catwalk"
                            ]
                        },
                        new()
                        {
                            Name = "Boxes",
                            StartLocations =
                            [
                                "A Main",
                                "Tree",
                                "Catwalk",
                                "Vines"
                            ]
                        }
                    ]
                },

                new()
                {
                    Name = "B",
                    EndLocations =
                    [
                        new()
                        {
                            Name = "Default",
                            StartLocations =
                            [
                                "B Main",
                                "Market"
                            ]
                        }
                    ]
                }
            ]
        },

        {
            "Haven",
            [
                new()
                {
                    Name = "A"
                },

                new()
                {
                    Name = "B"
                },

                new()
                {
                    Name = "C"
                }
            ]
        }
    };
}