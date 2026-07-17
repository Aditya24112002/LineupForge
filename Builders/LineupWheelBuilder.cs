using LineupForge.Data;
using LineupForge.Models;

public static class LineupWheelBuilder
{
    public static List<WheelRing> Build(
        string mapName)
    {
        List<WheelRing> rings = [];

        var sites =
            LineupData.GetSites(mapName);

        WheelRing siteRing = new()
        {
            InnerRatio = 0.10,
            OuterRatio = 0.30,
            TextRatio = 0.50
        };
        WheelRing endRing = new()
        {
            InnerRatio = 0.35,
            OuterRatio = 0.60,
            TextRatio = 0.50
        };
        WheelRing startRing = new()
        {
            InnerRatio = 0.65,
            OuterRatio = 0.90,
            TextRatio = 0.50
        };

        foreach (var site in sites)
        {
            siteRing.Sectors.Add(
                new WheelSectorData
                {
                    Name = site.Name,
                    ShortName = site.Name
                });
        }

        rings.Add(siteRing);
        rings.Add(endRing);
        rings.Add(startRing);

        return rings;
    }
    public static WheelRing BuildEndLocationRing(
    List<EndLocationData> locations)
    {
        WheelRing ring = new()
        {
            InnerRatio = 0.35,
            OuterRatio = 0.60,
            TextRatio = 0.50
        };

        foreach (var location in locations)
        {
            ring.Sectors.Add(
                new WheelSectorData
                {
                    Name = location.Name,
                    ShortName = location.Name
                });
        }

        return ring;
    }
    public static WheelRing BuildStartLocationRing(
    List<string> locations)
    {
        WheelRing ring = new()
        {
            InnerRatio = 0.65,
            OuterRatio = 0.90,
            TextRatio = 0.50
        };

        foreach (var location in locations)
        {
            ring.Sectors.Add(
                new WheelSectorData
                {
                    Name = location,
                    ShortName = location
                });
        }

        return ring;
    }
}