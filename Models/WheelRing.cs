namespace LineupForge.Models;

public class WheelRing
{
    // Inner Position Ratio
    public double InnerRatio { get; set; }
    // Outer Position Ratio
    public double OuterRatio { get; set; }
    // Text Placement Ratio
    public double TextRatio { get; set; }
    // Sectors contained in this ring.
    public List<WheelSectorData> Sectors { get; set; } = [];
}