using LineupForge.Data;
using LineupForge.Models;
using LineupForge.Services;
using LineupForge.Views.Dialogs;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LineupForge.Views.Controls;

/// <summary>
/// Wires the radial wheel's focused state, rendering, visual, and center-display components.
/// </summary>
public partial class RadialWheelControl : UserControl
{
    private readonly WheelStateManager _state = new();
    private readonly WheelRingUpdateService _ringUpdates = new();
    private readonly RadialWheelRenderer _renderer;
    private readonly SectorVisualStateController _sectorVisuals;
    private readonly CenterDisplayController _center;

    public RadialWheelControl()
    {
        InitializeComponent();

        _renderer = new RadialWheelRenderer(WheelCanvas, CenterDisplay);
        _sectorVisuals = new SectorVisualStateController(_renderer);
        _center = new CenterDisplayController(CenterDisplay, CenterText);
        _renderer.SectorMouseEnter += Sector_MouseEnter;
        _renderer.SectorMouseLeave += Sector_MouseLeave;
        _renderer.SectorMouseLeftButtonDown += Sector_MouseLeftButtonDown;

        Loaded += RadialWheelControl_Loaded;
        CompositionTarget.Rendering += SectorAnimationTick;
        CenterDisplay.MouseEnter += CenterDisplay_MouseEnter;
        CenterDisplay.MouseLeave += CenterDisplay_MouseLeave;
        CenterDisplay.MouseLeftButtonDown += CenterDisplay_MouseLeftButtonDown;
    }

    private void RadialWheelControl_Loaded(object sender, RoutedEventArgs e)
    {
        RenderCurrentState();
    }

    private void SectorAnimationTick(object? sender, EventArgs e) => _sectorVisuals.Tick();

    private void Sector_MouseEnter(object sender, MouseEventArgs e)
    {
        if (sender is not Path path || path.Tag is not WheelSectorViewData sector)
            return;

        if (path == _sectorVisuals.SelectedPath)
        {
            _sectorVisuals.HoverSelected(path, sector);
            return;
        }

        _sectorVisuals.Apply(path, sector, SectorState.Hovered);
        HandleSectorHover(sector);
        _center.ShowSector(sector, _state.CurrentState, _sectorVisuals.SelectedPath is not null);
    }

    private void HandleSectorHover(WheelSectorViewData sector)
    {
        switch (_state.CurrentState)
        {
            case WheelState.AgentSelection when sector.RingIndex == 0:
                if (_state.SetHoveredCategory(sector.Name) &&
                    _ringUpdates.RebuildAgentRing(_renderer.CurrentRings, sector.Name))
                    _renderer.Render(_renderer.CurrentRings);
                break;

            case WheelState.LineupSelection when sector.RingIndex == 0:
                if (!_state.SetActiveSite(sector.Name))
                    break;

                _ringUpdates.ClearStartLocationRing(_renderer.CurrentRings);
                _ringUpdates.RebuildEndLocationRing(_renderer.CurrentRings, _state.SelectedMap ?? "", sector.Name);
                _renderer.Render(_renderer.CurrentRings);
                break;

            case WheelState.LineupSelection when sector.RingIndex == 1:
                if (!_state.SetActiveEndLocation(sector.Name))
                    break;

                var locations = _ringUpdates.GetStartLocations(
                    _state.SelectedMap ?? "", _state.ActiveSite ?? "", sector.Name);
                if (locations is not null &&
                    _ringUpdates.RebuildStartLocationRing(_renderer.CurrentRings, locations))
                    _renderer.Render(_renderer.CurrentRings);
                break;
        }
    }

    private void Sector_MouseLeave(object sender, MouseEventArgs e)
    {
        if (sender is not Path path || path.Tag is not WheelSectorViewData sector)
            return;

        if (path == _sectorVisuals.SelectedPath)
        {
            _sectorVisuals.Apply(path, sector, SectorState.Selected);
            return;
        }

        _center.LeaveSector(_state.CurrentState, _sectorVisuals.SelectedPath is not null);
        _sectorVisuals.Apply(path, sector, SectorState.Normal);
    }

    private void Sector_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Path path || path.Tag is not WheelSectorViewData sector)
            return;

        if (_state.CurrentState == WheelState.LineupSelection && sector.RingIndex == 2)
        {
            if (_sectorVisuals.DeselectIfSelected(path, sector))
                return;

            _sectorVisuals.Select(path, sector);
            OpenLineup(new LineupSelection
            {
                Map = _state.SelectedMap ?? "",
                Agent = _state.SelectedAgent ?? "",
                Site = _state.ActiveSite ?? "",
                EndLocation = _state.ActiveEndLocation ?? "",
                StartLocation = sector.Name
            });
            return;
        }

        if (_state.CurrentState == WheelState.LineupSelection && sector.RingIndex == 1)
            return;

        if (_state.CurrentState == WheelState.AgentSelection && sector.RingIndex == 1)
        {
            _state.SelectAgent(sector.Name);
            ChangeState(WheelState.LineupSelection);
            return;
        }

        if (_state.CurrentState != WheelState.MapSelection && sector.RingIndex == 0)
            return;

        if (_sectorVisuals.DeselectIfSelected(path, sector))
        {
            _center.ShowSector(sector, _state.CurrentState, false);
            return;
        }

        _sectorVisuals.Select(path, sector);
        _center.ShowSector(sector, _state.CurrentState, true);

        if (_state.CurrentState == WheelState.MapSelection)
        {
            if (sector.IsAction)
            {
                OpenCreateLineupWindow();
                return;
            }

            _state.SelectMap(sector.Name);
            ChangeState(WheelState.AgentSelection);
        }
    }

    private void CenterDisplay_MouseEnter(object sender, MouseEventArgs e)
    {
        if (_state.CurrentState == WheelState.AgentSelection)
        {
            _state.ClearAgentContext();
            if (_ringUpdates.ClearAgentRing(_renderer.CurrentRings))
                _renderer.Render(_renderer.CurrentRings);
        }
        else if (_state.CurrentState == WheelState.LineupSelection)
        {
            _state.ClearLineupContext();
            _ringUpdates.ClearEndLocationRing(_renderer.CurrentRings);
            _ringUpdates.ClearStartLocationRing(_renderer.CurrentRings);
            _renderer.Render(_renderer.CurrentRings);
        }

        _center.MouseEnter(_state.CurrentState);
        RefreshCenter();
    }

    private void CenterDisplay_MouseLeave(object sender, MouseEventArgs e)
    {
        _center.MouseLeave(_state.CurrentState);
        RefreshCenter();
    }

    private void CenterDisplay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_state.CurrentState == WheelState.MapSelection)
            return;

        RefreshCenter();
        if (_state.GoBack())
        {
            _sectorVisuals.ClearSelection();
            RenderCurrentState();
        }
        _center.MouseEnter(_state.CurrentState);
    }

    private void ChangeState(WheelState newState)
    {
        _state.ChangeState(newState);
        _sectorVisuals.ClearSelection();
        RenderCurrentState();
    }

    private void RenderCurrentState()
    {
        _renderer.Render(_ringUpdates.BuildWheel(_state.CurrentState, _state.SelectedMap));
        RefreshCenter();
    }

    private void RefreshCenter() => _center.Refresh(
        _state.CurrentState, _state.SelectedMap, _state.SelectedAgent);

    private static void OpenLineup(LineupSelection selection)
    {
        string imagePath = LineupRepository.GetImagePath(selection);
        Debug.WriteLine(imagePath);
    }

    private static void OpenCreateLineupWindow()
    {
        CreateLineupDialog dialog = new();
        dialog.ShowDialog();
    }
}
