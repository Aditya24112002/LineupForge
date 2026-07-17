using LineupForge.Models;
namespace LineupForge.Data;
public static class LineupRepository
{
    public static string GetImagePath(
        LineupSelection selection)
    {
        return
            $"Assets/Lineups/" +
            $"{selection.Map}_" +
            $"{selection.Agent}_" +
            $"{selection.Site}_" +
            $"{selection.EndLocation}_" +
            $"{selection.StartLocation}.png";
    }
}