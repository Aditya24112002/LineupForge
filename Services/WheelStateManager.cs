using LineupForge.Models;

namespace LineupForge.Services;

/// <summary>
/// Owns the radial wheel's navigation and selections that survive a render.
/// </summary>
internal sealed class WheelStateManager
{
    private readonly Stack<WheelState> _history = [];

    public WheelState CurrentState { get; private set; } = WheelState.MapSelection;
    public string? SelectedMap { get; private set; }
    public string? SelectedAgent { get; private set; }
    public string? HoveredCategory { get; private set; }
    public string? ActiveSite { get; private set; }
    public string? ActiveEndLocation { get; private set; }

    public void SelectMap(string map) => SelectedMap = map;
    public void SelectAgent(string agent) => SelectedAgent = agent;

    public bool SetHoveredCategory(string category)
    {
        if (HoveredCategory == category)
            return false;

        HoveredCategory = category;
        return true;
    }

    public bool SetActiveSite(string site)
    {
        if (ActiveSite == site)
        {
            if (ActiveEndLocation is null)
                return false;

            ActiveEndLocation = null;
            return true;
        }

        ActiveSite = site;
        ActiveEndLocation = null;
        return true;
    }

    public bool SetActiveEndLocation(string endLocation)
    {
        if (ActiveEndLocation == endLocation)
            return false;

        ActiveEndLocation = endLocation;
        return true;
    }

    public void ClearAgentContext() => HoveredCategory = null;

    public void ClearLineupContext()
    {
        ActiveSite = null;
        ActiveEndLocation = null;
    }

    public void ChangeState(WheelState newState)
    {
        _history.Push(CurrentState);
        CurrentState = newState;
        ResetStateContext();
    }

    public bool GoBack()
    {
        if (_history.Count == 0)
            return false;

        CurrentState = _history.Pop();
        ResetStateContext();
        return true;
    }

    private void ResetStateContext()
    {
        if (CurrentState == WheelState.AgentSelection)
            HoveredCategory = null;

        if (CurrentState == WheelState.LineupSelection)
            ClearLineupContext();
    }
}
