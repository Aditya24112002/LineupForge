using System;
using System.Windows.Media;
using System.Windows.Media.Animation;
using LineupForge.Models;

namespace LineupForge.Animations;

public static class WheelAnimator
{
    public static void AnimateBrushColor(
        SolidColorBrush brush,
        Color target,
        int durationMs = 200)
    {
        ColorAnimation animation = new()
        {
            To = target,
            Duration = TimeSpan.FromMilliseconds(durationMs)
        };

        brush.BeginAnimation(
            SolidColorBrush.ColorProperty,
            animation);
    }

    public static void AnimateCenterState(
    Brush? brush,
    WheelState state)
    {
        AnimateBrush(
            brush,
            CenterTheme.GetStateColor(state));
    }

    public static void AnimateCenterHover(
    Brush? brush,
    WheelState state)
    {
        AnimateBrush(
            brush,

            state == WheelState.MapSelection
                ? CenterTheme.HoverMapColor
                : CenterTheme.HoverBackColor);
    }
    public static void AnimateMouseLeave(Brush? brush)
    {
        AnimateBrush(brush, CenterTheme.MouseLeave);
    }
    public static void AnimateBrush(
    Brush? brush,
    Color target,
    int duration = 200)
    {
        if (brush is not SolidColorBrush solidBrush)
            return;

        AnimateBrushColor(
            solidBrush,
            target,
            duration);
    }
}
