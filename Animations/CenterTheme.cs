using System.Windows.Media;
using LineupForge.Models;

namespace LineupForge.Animations;

public static class CenterTheme
{
    public static Color GetStateColor(
        WheelState state)
    {
        return state switch
        {
            WheelState.MapSelection
                => Colors.LimeGreen,

            WheelState.AgentSelection
                => Colors.Yellow,

            WheelState.LineupSelection
                => Colors.White,

            _ => Colors.Gray
        };
    }

    public static Color HoverMapColor =>
        Colors.DarkGray;

    public static Color HoverBackColor =>
        Colors.Red;

    public static Color MouseLeave =>
        Colors.Black;
}
