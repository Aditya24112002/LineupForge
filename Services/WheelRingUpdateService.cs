using LineupForge.Data;
using LineupForge.Models;

namespace LineupForge.Services;

/// <summary>
/// Builds the wheel for each state and replaces its context-dependent rings.
/// </summary>
internal sealed class WheelRingUpdateService
{
    public List<WheelRing> BuildWheel(WheelState state, string? selectedMap) => state switch
    {
        WheelState.MapSelection => global::MapWheelBuilder.Build(),
        WheelState.AgentSelection => global::AgentWheelBuilder.Build(),
        WheelState.LineupSelection => global::LineupWheelBuilder.Build(selectedMap ?? ""),
        _ => []
    };

    public bool RebuildAgentRing(List<WheelRing> rings, string categoryName)
    {
        var category = AgentData.GetCategory(categoryName);
        if (category is null || rings.Count < 2)
            return false;

        rings[1] = global::AgentWheelBuilder.BuildAgentRing(category.Agents);
        return true;
    }

    public bool ClearAgentRing(List<WheelRing> rings) => ReplaceRing(
        rings, 1, global::AgentWheelBuilder.BuildAgentRing([]));

    public bool RebuildEndLocationRing(List<WheelRing> rings, string selectedMap, string siteName)
    {
        var site = LineupData.GetSite(selectedMap, siteName);
        if (site is null || rings.Count < 2)
            return false;

        rings[1] = global::LineupWheelBuilder.BuildEndLocationRing(site.EndLocations);
        return true;
    }

    public bool ClearEndLocationRing(List<WheelRing> rings) => ReplaceRing(
        rings, 1, global::LineupWheelBuilder.BuildEndLocationRing([]));

    public bool RebuildStartLocationRing(List<WheelRing> rings, List<string> locations) => ReplaceRing(
        rings, 2, global::LineupWheelBuilder.BuildStartLocationRing(locations));

    public List<string>? GetStartLocations(string selectedMap, string siteName, string endLocationName)
    {
        var site = LineupData.GetSite(selectedMap, siteName);
        return site?.EndLocations.FirstOrDefault(location => location.Name == endLocationName)?.StartLocations;
    }

    public bool ClearStartLocationRing(List<WheelRing> rings) => ReplaceRing(
        rings, 2, global::LineupWheelBuilder.BuildStartLocationRing([]));

    private static bool ReplaceRing(List<WheelRing> rings, int index, WheelRing replacement)
    {
        if (rings.Count <= index)
            return false;

        rings[index] = replacement;
        return true;
    }
}
