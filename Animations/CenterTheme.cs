using System.Windows.Media;
using LineupForge.Views.Controls;

namespace LineupForge.Animations;

public static class CenterTheme
{
    public static Color GetStateColor(
        RadialWheelControl.WheelState state)
    {
        return state switch
        {
            RadialWheelControl.WheelState.MapSelection
                => Colors.LimeGreen,

            RadialWheelControl.WheelState.AgentSelection
                => Colors.Yellow,

            RadialWheelControl.WheelState.LineupSelection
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