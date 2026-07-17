using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using static LineupForge.Views.Controls.RadialWheelControl;
public class WheelSectorViewData
{
    public int RingIndex { get; set; }
    // Basic properties
    public string Name { get; set; } = "";
    public Brush NormalBrush { get; set; } = Brushes.SteelBlue;
    public Brush HoverBrush { get; set; } = Brushes.Orange;
    public Brush SelectBrush { get; set; } = Brushes.LimeGreen;
    // State properties
    public SectorState CurrentState { get; set; } = SectorState.Normal;
    // Geometry properties
    public double OuterStartAngle { get; set; }
    public double OuterEndAngle { get; set; }
    public double InnerStartAngle { get; set; }
    public double InnerEndAngle { get; set; }
    public double InnerRadius { get; set; }
    public double OuterRadius { get; set; }
    // Animation properties
    public double CurrentRadiusOffset { get; set; }
    public double TargetRadiusOffset { get; set; }
    public double CurrentAngleOffset { get; set; }
    public double TargetAngleOffset { get; set; }

    public TextBlock? Label { get; set; }
    public Path? Path { get; set; }
    public bool IsAction { get; set; }
}