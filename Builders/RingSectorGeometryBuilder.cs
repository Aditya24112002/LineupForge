using System.Windows;
using System.Windows.Media;

namespace LineupForge.Builders;

public static class RingSectorGeometryBuilder
{
    private static double ToRadians(double degrees)
    {
        return (degrees - 90) * Math.PI / 180.0;
    }

    public static Geometry Create(
        double centerX,
        double centerY,
        double innerRadius,
        double outerRadius,
        double outerStartAngle,
        double outerEndAngle,
        double innerStartAngle,
        double innerEndAngle)
    {
        double outerStartRad = ToRadians(outerStartAngle);
        double outerEndRad = ToRadians(outerEndAngle);
        double innerEndRad = ToRadians(innerEndAngle);
        double innerStartRad = ToRadians(innerStartAngle);

        Point outerStart = new(
            centerX + outerRadius * Math.Cos(outerStartRad) ,
            centerY + outerRadius * Math.Sin(outerStartRad) );

        Point outerEnd = new(
            centerX + outerRadius * Math.Cos(outerEndRad),
            centerY + outerRadius * Math.Sin(outerEndRad));

        Point innerEnd = new(
            centerX + innerRadius * Math.Cos(innerEndRad),
            centerY + innerRadius * Math.Sin(innerEndRad));

        Point innerStart = new(
            centerX + innerRadius * Math.Cos(innerStartRad),
            centerY + innerRadius* Math.Sin(innerStartRad));

        double outerSweep = Math.Abs(outerEndAngle - outerStartAngle);

        double innerSweep = Math.Abs(innerEndAngle - innerStartAngle);

        bool isLargeArc = outerSweep > 180 || innerSweep > 180;

        PathFigure figure = new()
        {
            StartPoint = outerStart,
            IsClosed = true
        };

        figure.Segments.Add(
            new ArcSegment(
                outerEnd,
                new Size(outerRadius, outerRadius),
                0,
                isLargeArc,
                SweepDirection.Clockwise,
                true));

        figure.Segments.Add(
            new LineSegment(innerEnd, true));

        figure.Segments.Add(
            new ArcSegment(
                innerStart,
                new Size(innerRadius, innerRadius),
                0,
                isLargeArc,
                SweepDirection.Counterclockwise,
                true));

        figure.Segments.Add(
            new LineSegment(outerStart, true));

        return new PathGeometry(
            new[] { figure });
    }
}