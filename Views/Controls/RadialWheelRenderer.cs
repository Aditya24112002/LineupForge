using LineupForge.Builders;
using LineupForge.Helpers;
using LineupForge.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LineupForge.Views.Controls;

/// <summary>Creates and owns the canvas elements that represent wheel rings.</summary>
internal sealed class RadialWheelRenderer
{
    private readonly Canvas _wheelCanvas;
    private readonly Border _centerDisplay;
    private readonly List<WheelSectorViewData> _sectors = [];

    public RadialWheelRenderer(Canvas wheelCanvas, Border centerDisplay)
    {
        _wheelCanvas = wheelCanvas;
        _centerDisplay = centerDisplay;
    }

    public event MouseEventHandler? SectorMouseEnter;
    public event MouseEventHandler? SectorMouseLeave;
    public event MouseButtonEventHandler? SectorMouseLeftButtonDown;

    public IReadOnlyList<WheelSectorViewData> Sectors => _sectors;
    public List<WheelRing> CurrentRings { get; private set; } = [];

    public void Render(List<WheelRing> rings)
    {
        CurrentRings = rings;
        _wheelCanvas.Children.Clear();
        _sectors.Clear();

        for (int ringIndex = 0; ringIndex < rings.Count; ringIndex++)
        {
            var ring = rings[ringIndex];
            var geometry = WheelGeometryHelper.GenerateSectors(ring.Sectors);

            for (int i = 0; i < geometry.Count; i++)
            {
                DrawSector(ringIndex, geometry[i].Name, ring.Sectors[i].IsAction,
                    geometry[i].StartAngle, geometry[i].EndAngle,
                    ring.InnerRatio, ring.OuterRatio, ring.TextRatio);
            }
        }
    }

    public Geometry BuildSectorGeometry(WheelSectorViewData sector, double radiusOffset = 0, double angleOffset = 0)
    {
        return RingSectorGeometryBuilder.Create(
            _wheelCanvas.Width / 2,
            _wheelCanvas.Height / 2,
            Math.Max(1, sector.InnerRadius - radiusOffset / 2),
            sector.OuterRadius + radiusOffset,
            sector.OuterStartAngle - angleOffset,
            sector.OuterEndAngle + angleOffset,
            sector.InnerStartAngle - angleOffset,
            sector.InnerEndAngle + angleOffset);
    }

    private void DrawSector(int ringIndex, string name, bool isAction, double startAngle, double endAngle,
        double innerRatio, double outerRatio, double textRatio)
    {
        const double inwardAngleOffset = 0.5;
        double centerX = _wheelCanvas.Width / 2;
        double centerY = _wheelCanvas.Height / 2;
        double centerDisplayRadius = Math.Min(_centerDisplay.ActualWidth, _centerDisplay.ActualHeight) / 2;
        double canvasAvailableRadius = Math.Min(_wheelCanvas.ActualWidth, _wheelCanvas.ActualHeight) / 2;
        double innerRadius = centerDisplayRadius + (canvasAvailableRadius - centerDisplayRadius) * innerRatio;
        double outerRadius = centerDisplayRadius + (canvasAvailableRadius - centerDisplayRadius) * outerRatio;

        var sector = new WheelSectorViewData
        {
            RingIndex = ringIndex,
            Name = name,
            IsAction = isAction,
            NormalBrush = isAction ? Brushes.MediumPurple : Brushes.SteelBlue,
            HoverBrush = isAction ? Brushes.DeepSkyBlue : Brushes.Orange,
            SelectBrush = isAction ? Brushes.DeepSkyBlue : Brushes.Green,
            OuterStartAngle = startAngle + inwardAngleOffset,
            OuterEndAngle = endAngle - inwardAngleOffset,
            InnerStartAngle = startAngle + inwardAngleOffset,
            InnerEndAngle = endAngle - inwardAngleOffset,
            InnerRadius = innerRadius,
            OuterRadius = outerRadius
        };

        var path = new Path
        {
            Data = BuildSectorGeometry(sector),
            Fill = sector.NormalBrush,
            Stroke = Brushes.White,
            StrokeThickness = 2,
            Tag = sector,
            Cursor = Cursors.Hand
        };

        sector.Path = path;
        _sectors.Add(sector);
        _wheelCanvas.Children.Add(path);
        path.MouseEnter += (_, e) => SectorMouseEnter?.Invoke(path, e);
        path.MouseLeave += (_, e) => SectorMouseLeave?.Invoke(path, e);
        path.MouseLeftButtonDown += (_, e) => SectorMouseLeftButtonDown?.Invoke(path, e);

        double midAngle = (startAngle + endAngle) / 2;
        double textRadius = innerRadius + (outerRadius - innerRadius) * textRatio;
        double radians = (midAngle - 90) * Math.PI / 180;
        double textX = centerX + textRadius * Math.Cos(radians);
        double textY = centerY + textRadius * Math.Sin(radians);
        var label = new TextBlock
        {
            Text = name,
            Foreground = Brushes.White,
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            IsHitTestVisible = false
        };
        label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(label, textX - label.DesiredSize.Width / 2);
        Canvas.SetTop(label, textY - label.DesiredSize.Height / 2);
        sector.Label = label;
        _wheelCanvas.Children.Add(label);
        Panel.SetZIndex(label, 100);
    }
}
