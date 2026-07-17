using LineupForge.Helpers;
using LineupForge.Models;
using LineupForge.Views.Controls;
public static class MapWheelBuilder
{
    public static List<WheelRing> Build()
    {
        var maps1 = new List<string> { "Fracture" }; // bugfix needed
        var maps = new List<string> { "Abyss", "Ascent", "Bind", "Breeze", "Corrode", "Fracture", "Haven", "Icebox", "Lotus", "Pearl", "Split", "Sunset" };
        
        WheelRing mapsRing = new()
        {
            InnerRatio = 0.01,
            OuterRatio = 0.75,
            TextRatio = 0.75
        };

        foreach (var map in maps)
        {
            mapsRing.Sectors.Add(
                new WheelSectorData
                {
                    Name = map,
                    ShortName = map
                });
        }
        mapsRing.Sectors.Add(new WheelSectorData
        {
            Name = "+",
            ShortName = "+",
            IsAction = true
        });
        return [mapsRing];
    }
}