using LineupForge.Animations;
using LineupForge.Models;
using System.Windows.Controls;

namespace LineupForge.Views.Controls;

/// <summary>Owns the radial wheel center's text and color transitions.</summary>
internal sealed class CenterDisplayController
{
    private readonly Border _display;
    private readonly TextBlock _text;

    public CenterDisplayController(Border display, TextBlock text)
    {
        _display = display;
        _text = text;
    }

    public bool IsHovering { get; private set; }

    public void MouseEnter(WheelState state)
    {
        IsHovering = true;
        WheelAnimator.AnimateCenterHover(_display.Background, state);
    }

    public void MouseLeave(WheelState state)
    {
        IsHovering = false;
        WheelAnimator.AnimateCenterState(_display.Background, state);
    }

    public void ShowSector(WheelSectorViewData sector, WheelState state, bool hasSelectedSector)
    {
        if (!hasSelectedSector && state == WheelState.MapSelection)
            _text.Text = Prefix(sector.Name);
        if (sector.IsAction)
            _text.Text = "ADD";

        WheelAnimator.AnimateCenterState(_display.Background, state);
    }

    public void LeaveSector(WheelState state, bool hasSelectedSector)
    {
        if (!hasSelectedSector && state == WheelState.MapSelection)
            _text.Text = "MAPS";

        WheelAnimator.AnimateMouseLeave(_display.Background);
    }

    public void Refresh(WheelState state, string? selectedMap, string? selectedAgent)
    {
        if (IsHovering)
        {
            _text.Text = state == WheelState.MapSelection ? "MAPS" : "BACK";
            return;
        }

        _text.Text = state switch
        {
            WheelState.MapSelection => "MAPS",
            WheelState.AgentSelection => Prefix(selectedMap) ?? "MAP",
            WheelState.LineupSelection => Prefix(selectedAgent) ?? "AGENT",
            _ => "MAPS"
        };
    }

    private static string? Prefix(string? name)
    {
        if (name is null)
            return null;

        string first = name[0].ToString().ToUpper();
        string middle = name[name.Length / 2].ToString().ToUpper();
        string last = name[^1].ToString().ToUpper();
        if (middle == " " || middle == first || middle == last)
            middle = name[Math.Min(name.Length - 1, (name.Length / 2) + 1)].ToString().ToUpper();

        return first + middle + last;
    }
}
