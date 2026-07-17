using LineupForge.Models;
using System.Windows.Controls.Primitives;

namespace LineupForge.Helpers;

public static class WheelGeometryHelper
{
    public static List<WheelSectorGeometry> GenerateSectors(List <string> items)
    {
        if (items.Count == 0)
            return [];
        List<WheelSectorGeometry> sectors = [];
        double sliceAngle = 360.0 / items.Count;
        double offset = 0.0;
        for (int i = 0; i < items.Count; i++)
        {
            offset = -(sliceAngle/2);
            sectors.Add(new WheelSectorGeometry
            {
                    Name = items[i],
                    StartAngle = i * sliceAngle + offset,
                    EndAngle = (i + 1) * sliceAngle + offset,
                    MidAngle = (i + 0.5) * sliceAngle + offset
                });
        }
        return sectors;
    }
    public static List<WheelSectorGeometry>GenerateSectors(List<WheelSectorData> items)
    {
        if (items.Count == 0)
            return [];
        List<WheelSectorGeometry> sectors = [];
        double sliceAngle = 360.0 / items.Count;
        double offset = 0.0;

        for (int i = 0; i < items.Count; i++)
        {
            offset = -(sliceAngle / 2);
            sectors.Add(new WheelSectorGeometry
            {
                Name = items[i].Name,
                StartAngle = i * sliceAngle + offset,
                EndAngle = (i + 1) * sliceAngle + offset,
                MidAngle = (i + 0.5) * sliceAngle + offset
            });
        }

        return sectors;
    }
}