using LineupForge.Models;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace LineupForge.Views.Controls;

/// <summary>Applies sector visual states and advances their geometry animation.</summary>
internal sealed class SectorVisualStateController
{
    private readonly RadialWheelRenderer _renderer;
    private readonly DropShadowEffect _hoverGlow = new()
    {
        BlurRadius = 20, ShadowDepth = 0, Opacity = 1, Color = Colors.White
    };
    private readonly DropShadowEffect _selectGlow = new()
    {
        BlurRadius = 35, ShadowDepth = 0, Opacity = 1, Color = Colors.LimeGreen
    };

    public SectorVisualStateController(RadialWheelRenderer renderer) => _renderer = renderer;
    public Path? SelectedPath { get; private set; }

    public void Apply(Path path, WheelSectorViewData sector, SectorState state)
    {
        switch (state)
        {
            case SectorState.Normal:
                sector.TargetAngleOffset = 0; sector.TargetRadiusOffset = 0;
                path.Fill = sector.NormalBrush; path.Opacity = 1; path.StrokeThickness = 2; path.Effect = null;
                break;
            case SectorState.Hovered:
                sector.TargetAngleOffset = 0.5; sector.TargetRadiusOffset = 10;
                path.Fill = sector.HoverBrush; path.Opacity = 1; path.StrokeThickness = 2; path.Effect = _hoverGlow;
                break;
            case SectorState.Selected:
                sector.TargetAngleOffset = 0.5; sector.TargetRadiusOffset = 10;
                path.Fill = sector.SelectBrush; path.Opacity = 1; path.StrokeThickness = 2; path.Effect = _selectGlow;
                break;
        }
        sector.CurrentState = state;
    }

    public void HoverSelected(Path path, WheelSectorViewData sector)
    {
        Apply(path, sector, SectorState.Selected);
        path.Effect = _hoverGlow;
    }

    public void Select(Path path, WheelSectorViewData sector)
    {
        if (SelectedPath is not null && SelectedPath.Tag is WheelSectorViewData previous)
            Apply(SelectedPath, previous, SectorState.Normal);

        SelectedPath = path;
        Apply(path, sector, SectorState.Selected);
    }

    public bool DeselectIfSelected(Path path, WheelSectorViewData sector)
    {
        if (SelectedPath != path)
            return false;

        Apply(path, sector, SectorState.Hovered);
        SelectedPath = null;
        return true;
    }

    public void ClearSelection()
    {
        SelectedPath = null;
    }

    public void Tick()
    {
        foreach (var sector in _renderer.Sectors)
        {
            sector.CurrentRadiusOffset += (sector.TargetRadiusOffset - sector.CurrentRadiusOffset) * 0.1;
            sector.CurrentAngleOffset += (sector.TargetAngleOffset - sector.CurrentAngleOffset) * 0.1;
            if (sector.Path is null ||
                (Math.Abs(sector.TargetRadiusOffset - sector.CurrentRadiusOffset) <= 0.01 &&
                 Math.Abs(sector.TargetAngleOffset - sector.CurrentAngleOffset) <= 0.001))
                continue;

            sector.Path.Data = _renderer.BuildSectorGeometry(sector, sector.CurrentRadiusOffset, sector.CurrentAngleOffset);
        }
    }
}
