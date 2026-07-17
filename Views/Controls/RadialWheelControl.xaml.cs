using LineupForge.Animations;
using LineupForge.Data;
using LineupForge.Helpers;
using LineupForge.Models;
using LineupForge.Views.Dialogs;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace LineupForge.Views.Controls;


public partial class RadialWheelControl : UserControl
{
    private Path? _selectedSector;
    private readonly List<WheelSectorViewData> _allSectors = [];
    private List<WheelRing> _currentRings = [];
    // Constructor
    public RadialWheelControl()
    {
        InitializeComponent();

        Loaded += RadialWheelControl_Loaded;
        CompositionTarget.Rendering += SectorAnimationTick;
        CenterDisplay.MouseEnter += CenterDisplay_MouseEnter;
        CenterDisplay.MouseLeave += CenterDisplay_MouseLeave;
        CenterDisplay.MouseLeftButtonDown += CenterDisplay_MouseLeftButtonDown;
    }

    // Angle to radians conversion
    private static double ToRad(double degree) { return degree * Math.PI / 180; }
    //Selection History
    private string? _selectedMap;
    private string? _selectedAgent;
    private string? _selectedStartLocation;
    private string? _hoveredCategory;
    private string? _activeSite;
    private string? _activeEndLocation;
    private readonly Stack<WheelState> _stateHistory = [];


    //Bools
    private bool CanUpdateCenterText()
    {
        return _currentState == WheelState.MapSelection;
    }

    private bool _isHoveringCenter;

    // Temporary Shorter Name Generator for Center Text
    private static string Pfx(string name)
    {
        if (name == null)
            return null;
        string s1 = name[0].ToString().ToUpper();
        string s2 = name[(name.Length/2)].ToString().ToUpper();
        string s3 = name[^1].ToString().ToUpper();
        if (s2 == " " || s2 == s1 || s2 == s3) 
        {
            s2 = name[Math.Min(name.Length - 1, (name.Length / 2) + 1)].ToString().ToUpper();
        }

        return (s1+s2+s3);
    }
    // Radial Wheel Loaded Event Handler
    private void RadialWheelControl_Loaded(
    object sender,
    RoutedEventArgs e)
    {
        RenderWheel(MapWheelBuilder.Build());
        UpdateCenterDisplay();
    }
    // Enum for sector states
    public enum SectorState
    {
        Normal,
        Hovered,
        Selected
    }
    
    // Method to apply visual state changes to a sector
    private void ApplySectorState(
        Path path,
        WheelSectorViewData sector,
        SectorState state)
    {
        switch (state)
        {
            case SectorState.Normal:
                sector.TargetAngleOffset = 0.0;
                sector.TargetRadiusOffset = 0.0;
                path.Fill = sector.NormalBrush;
                path.Opacity = 1.0;
                path.StrokeThickness = 2;
                path.Effect = null;
                break;
            case SectorState.Hovered:
                sector.TargetAngleOffset = 0.5;
                sector.TargetRadiusOffset = 10;
                path.Fill = sector.HoverBrush;
                path.Opacity = 1.0;
                path.StrokeThickness = 2;
                path.Effect = HoverGlow;
                break;
            case SectorState.Selected:
                sector.TargetAngleOffset = 0.5;
                sector.TargetRadiusOffset = 10;
                path.Fill = sector.SelectBrush;
                path.Opacity = 1.0;
                path.StrokeThickness = 2;
                path.Effect = SelectGlow;
                break;
        }
        sector.CurrentState = state;
    }
    // Predefined glow effects for hover and select states
    private readonly DropShadowEffect HoverGlow = new()
    {
        BlurRadius = 20,
        ShadowDepth = 0,
        Opacity = 1.0,
        Color = Colors.White
    };
    private readonly DropShadowEffect SelectGlow = new()
    {
        BlurRadius = 35,
        ShadowDepth = 0,
        Opacity = 1.0,
        Color = Colors.LimeGreen
    };

    // Animation tick for smooth transitions
    private void SectorAnimationTick(object? sender, EventArgs e)
    {
        foreach (var sector in _allSectors)
        {
            sector.CurrentRadiusOffset +=
                (sector.TargetRadiusOffset - sector.CurrentRadiusOffset) * 0.1;

            sector.CurrentAngleOffset +=
                (sector.TargetAngleOffset - sector.CurrentAngleOffset) * 0.1;

            if (sector.Path == null)
                continue;

            if (
                Math.Abs(sector.TargetRadiusOffset - sector.CurrentRadiusOffset) > 0.01 ||
                Math.Abs(sector.TargetAngleOffset - sector.CurrentAngleOffset) > 0.001)
            {
                sector.Path.Data =
                    BuildSectorGeometry(
                        sector,
                        sector.CurrentRadiusOffset,
                        sector.CurrentAngleOffset);
            }
        }
    }
    // Sector Mouse Events
    private void Sector_MouseEnter(
        object sender,
        MouseEventArgs e)
    {
        if (sender is not Path path)
            return;
        if (path.Tag is not WheelSectorViewData sector)
            return;
        if(path == _selectedSector)
        {
            ApplySectorState(path, sector, SectorState.Selected);
            path.Effect = HoverGlow;
            return;
        }
        ApplySectorState(path, sector, SectorState.Hovered);
        if (_currentState == WheelState.AgentSelection && sector.RingIndex == 0)
        {
            if (_hoveredCategory != sector.Name)
            {
                _hoveredCategory = sector.Name;
                var category = AgentData.GetCategory(_hoveredCategory);
                if (category != null)
                {
                    RebuildAgentRing(category.Name);
                }
            }
        }
        if (_currentState == WheelState.LineupSelection && sector.RingIndex == 0)
        {
            if (_activeSite == sector.Name)
            {
                if (_activeEndLocation != null)
                {
                    _activeEndLocation = null;
                    ClearStartLocationRing();
                }
            }
            else
            {
                _activeSite = sector.Name;
                _activeEndLocation = null;

                ClearStartLocationRing();
                RebuildEndLocationRing(sector.Name);
            }
        }
        if (_currentState == WheelState.LineupSelection && sector.RingIndex == 1)
        {
            if (_activeEndLocation != sector.Name)
            {
                _activeEndLocation = sector.Name;
                var site =
                    LineupData.GetSite(_selectedMap ?? "",_activeSite ?? "");
                if (site == null)
                    return;
                var endLocation = site.EndLocations.FirstOrDefault(x => x.Name == sector.Name);
                if (endLocation != null)
                {
                    RebuildStartLocationRing(endLocation.StartLocations);
                }
            }
        }
        if (_selectedSector == null && CanUpdateCenterText())
            CenterText.Text = Pfx(sector.Name);
        if (sector.IsAction)
            CenterText.Text = "ADD";
        WheelAnimator.AnimateCenterState(CenterDisplay.Background, _currentState);
    }
    private void Sector_MouseLeave(
        object sender,
        MouseEventArgs e)
    {
        if (sender is not Path path)
            return;
        if (path.Tag is not WheelSectorViewData sector)
            return;
        if (path == _selectedSector)
        {
            ApplySectorState(path, sector, SectorState.Selected);
            return;
        }
        if (_selectedSector == null && CanUpdateCenterText())
            CenterText.Text = "MAPS";
        WheelAnimator.AnimateMouseLeave(CenterDisplay.Background);
        ApplySectorState(path, sector, SectorState.Normal);
    }
    private void Sector_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not Path path)
            return;

        if (path.Tag is not WheelSectorViewData sector)
            return;

        if (_currentState == WheelState.LineupSelection && sector.RingIndex == 2)
        {
            if (_selectedSector == path)
            {
                ApplySectorState(path, sector, SectorState.Hovered);
                _selectedSector = null;
                return;
            }
            if (_selectedSector != null && _selectedSector.Tag is WheelSectorViewData oldSector)
            {
                ApplySectorState(_selectedSector,oldSector, SectorState.Normal);
            }
            _selectedSector = path;
            ApplySectorState(path,sector, SectorState.Selected);
            
            LineupSelection selection = new()
            {
                Map = _selectedMap ?? "",
                Agent = _selectedAgent ?? "",
                Site = _activeSite ?? "",
                EndLocation = _activeEndLocation ?? "",
                StartLocation = sector.Name
            };
            OpenLineup(selection);
            return;
        }

        if (_currentState == WheelState.LineupSelection && sector.RingIndex == 1)
        {
            return;
        }

        if (_currentState == WheelState.AgentSelection && sector.RingIndex == 1)
        {
            _selectedAgent = sector.Name;
            ChangeState(WheelState.LineupSelection);
            return;
        }

        if (_currentState != WheelState.MapSelection && sector.RingIndex == 0)
            return;

        if(_selectedSector == path)
        {
            ApplySectorState(path, sector, SectorState.Hovered);
            _selectedSector = null;
            if (CanUpdateCenterText())
                CenterText.Text = Pfx(sector.Name);
            if (sector.IsAction)
                CenterText.Text = "ADD";
            return;
        }

        if (_selectedSector != null)
        {
            if (_selectedSector.Tag is WheelSectorViewData oldSector)
            {
                ApplySectorState(_selectedSector,oldSector, SectorState.Normal);
            }
        }

        _selectedSector = path;
        ApplySectorState(path, sector, SectorState.Selected);
        if (CanUpdateCenterText())
            CenterText.Text = Pfx(sector.Name);
        if (sector.IsAction)
            CenterText.Text = "ADD";

        // Temporary navigation logic to move to the next wheel state after a selection is made

        if (_currentState == WheelState.MapSelection)
        {
            if (sector.IsAction)
            {
                OpenCreateLineupWindow();
                return;
            }

            _selectedMap = sector.Name;
            ChangeState(WheelState.AgentSelection);
        }
        WheelAnimator.AnimateCenterState(CenterDisplay.Background, _currentState);
    }
    private void CenterDisplay_MouseEnter(
    object sender,
    MouseEventArgs e)
    {
        _isHoveringCenter = true;
        if (_currentState == WheelState.AgentSelection)
        {
            ClearAgentRing();
        }

        if (_currentState == WheelState.LineupSelection)
        {
            ClearEndLocationRing();
            ClearStartLocationRing();
            _activeSite = null;
            _activeEndLocation = null;
        }
        WheelAnimator.AnimateCenterHover(CenterDisplay.Background,_currentState);
        UpdateCenterDisplay();
    }
    private void CenterDisplay_MouseLeave(
    object sender,
    MouseEventArgs e)
    {
        _isHoveringCenter = false;
        WheelAnimator.AnimateCenterState(CenterDisplay.Background,_currentState);
        UpdateCenterDisplay();
    }
    private void CenterDisplay_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (_currentState == WheelState.MapSelection)
            return;
        UpdateCenterDisplay();
        GoBack();
        WheelAnimator.AnimateCenterHover(CenterDisplay.Background, _currentState);
    }
    private void UpdateCenterDisplay()
    {
        if (_isHoveringCenter)
        {
            CenterText.Text =
                _currentState == WheelState.MapSelection
                ? "MAPS"
                : "BACK";

            return;
        }

        switch (_currentState)
        {
            case WheelState.MapSelection:
                CenterText.Text = "MAPS";
                break;

            case WheelState.AgentSelection:
                CenterText.Text = Pfx(_selectedMap) ?? "MAP";
                break;

            case WheelState.LineupSelection:
                CenterText.Text = Pfx(_selectedAgent) ?? "AGENT";
                break;
        }
    }
    // Enum for wheel selection states
    public enum WheelState
    {
        MapSelection,
        AgentSelection,
        LineupSelection
    }
    private WheelState _currentState = WheelState.MapSelection;
    private void ChangeState(WheelState newState)
    {
        _stateHistory.Push(_currentState);
        _selectedSector = null;
        _currentState = newState;
        RenderCurrentState();
    }
    // Back Logic
    private void GoBack()
    {
        if (_stateHistory.Count == 0)
            return;
        _selectedSector = null;
        _currentState = _stateHistory.Pop();
        RenderCurrentState();
    }
    // Wheel Selection State 
    private void RenderCurrentState()
    {
        switch (_currentState)
        {
            case WheelState.MapSelection:
                RenderWheel(MapWheelBuilder.Build());
                break;

            case WheelState.AgentSelection:
                _hoveredCategory = null;
                RenderWheel(AgentWheelBuilder.Build());
                break;

            case WheelState.LineupSelection:
                _activeSite = null;
                _activeEndLocation = null;
                BuildLineupWheel();
                break;
        }
        UpdateCenterDisplay();
    }
    private void RenderWheel(List<WheelRing> rings)
    {
        _currentRings = rings;
        WheelCanvas.Children.Clear();
        _allSectors.Clear();

        for (int ringIndex = 0; ringIndex < rings.Count; ringIndex++)
        {
            var ring = rings[ringIndex];
            var geometry = WheelGeometryHelper.GenerateSectors(ring.Sectors);

            for (int i = 0; i < geometry.Count; i++)
            {
                DrawSector(
                    ringIndex,
                    geometry[i].Name,
                    ring.Sectors[i].IsAction,
                    geometry[i].StartAngle,
                    geometry[i].EndAngle,
                    ring.InnerRatio,
                    ring.OuterRatio,
                    ring.TextRatio);
            }
        }
    }
    private void BuildLineupWheel()
    {
        RenderWheel(LineupWheelBuilder.Build(_selectedMap ?? ""));
    }
    //Agent Wheel Rebuild and Clear
    private void RebuildAgentRing(
    string categoryName)
    {
        var category =
            AgentData.GetCategory(
                categoryName);

        if (category == null)
            return;

        if (_currentRings.Count < 2)
            return;

        _currentRings[1] =
            AgentWheelBuilder.BuildAgentRing(category.Agents);
        RenderWheel(_currentRings);
    }
    private void ClearAgentRing()
    {
        _hoveredCategory = null;
        if (_currentRings.Count < 2)
            return;

        _currentRings[1] =
            AgentWheelBuilder.BuildAgentRing([]);

        RenderWheel(_currentRings);
    }
    // End Location Wheel Rebild and Clear
    private void RebuildEndLocationRing(
    string siteName)
    {
        var site =
            LineupData.GetSite(
                _selectedMap ?? "",
                siteName);

        if (site == null)
            return;

        if (_currentRings.Count < 2)
            return;

        _currentRings[1] =
            LineupWheelBuilder.BuildEndLocationRing(
                site.EndLocations);

        RenderWheel(_currentRings);
    }
    private void ClearEndLocationRing()
    {
        if (_currentRings.Count < 2)
            return;

        _currentRings[1] =
            LineupWheelBuilder.BuildEndLocationRing([]);

        RenderWheel(_currentRings);
    }
    // Start Location Wheel Rebuild and Clear
    private void RebuildStartLocationRing(
    List<string> locations)
    {
        if (_currentRings.Count < 3)
            return;

        _currentRings[2] =
            LineupWheelBuilder.BuildStartLocationRing(
                locations);

        RenderWheel(_currentRings);
    }
    private void ClearStartLocationRing()
    {
        if (_currentRings.Count < 3)
            return;

        _currentRings[2] = LineupWheelBuilder.BuildStartLocationRing([]);

        RenderWheel(_currentRings);
    }
    //Opening Show Lineup
    private void OpenLineup(LineupSelection selection)
    {
        string imagePath =LineupRepository.GetImagePath(selection);
        Debug.WriteLine(imagePath);
    }
    //Opening Add Lineup
    private void OpenCreateLineupWindow()
    {
        CreateLineupDialog dialog = new();
        dialog.ShowDialog();
    }

    // Helper method to build the geometry for a sector with optional offsets for hover and select states
    private Geometry BuildSectorGeometry(
        WheelSectorViewData sector,
        double radiusOffset = 0.0,
        double angleOffset = 0.0)
    {
        return RingSectorGeometryBuilder.Create(
            WheelCanvas.Width / 2,
            WheelCanvas.Height / 2,
            Math.Max(1,sector.InnerRadius - radiusOffset / 2),
            sector.OuterRadius + radiusOffset,
            sector.OuterStartAngle - angleOffset,
            sector.OuterEndAngle + angleOffset,
            sector.InnerStartAngle - angleOffset,
            sector.InnerEndAngle + angleOffset
            );
    }
    // Method to draw a sector on the wheel based on the provided name and angle range
    private void DrawSector(
        int ringIndex,
        string name,
        bool isAction,
        double startAngle,
        double endAngle,
        double InnerRatio,
        double OuterRatio,
        double TextRatio)
    {
        double inwardAngleOffset = 0.5;
        double centerX = WheelCanvas.Width / 2;
        double centerY = WheelCanvas.Height / 2;

        double centerDisplayRadius = Math.Min(CenterDisplay.ActualWidth, CenterDisplay.ActualHeight) / 2;
        double canvasAvailableRadius = Math.Min(WheelCanvas.ActualWidth, WheelCanvas.ActualHeight) / 2;

        double InnerRadius = centerDisplayRadius + (canvasAvailableRadius - centerDisplayRadius) * InnerRatio;
        double OuterRadius = centerDisplayRadius + (canvasAvailableRadius - centerDisplayRadius) * OuterRatio;


        var sectorData = new WheelSectorViewData
        {
            RingIndex = ringIndex,
            Name = name,
            IsAction = isAction,
            NormalBrush = Brushes.SteelBlue,
            HoverBrush = Brushes.Orange,
            SelectBrush = Brushes.Green,

            OuterStartAngle = startAngle + inwardAngleOffset,
            OuterEndAngle = endAngle - inwardAngleOffset,
            InnerStartAngle = startAngle + inwardAngleOffset,
            InnerEndAngle = endAngle - inwardAngleOffset,

            InnerRadius = InnerRadius,
            OuterRadius = OuterRadius
        };

        //Temporary colour
        if (isAction)
        {
            sectorData.NormalBrush = Brushes.MediumPurple;
            sectorData.HoverBrush = Brushes.DeepSkyBlue;
            sectorData.SelectBrush = Brushes.DeepSkyBlue;
        }

        Path path = new()
        {
            Data = RingSectorGeometryBuilder.Create(
                    centerX,
                    centerY,
                    InnerRadius,
                    OuterRadius,

                    startAngle + inwardAngleOffset,
                    endAngle - inwardAngleOffset,
                    startAngle + inwardAngleOffset,
                    endAngle - inwardAngleOffset),

            Fill = sectorData.NormalBrush,
            Stroke = Brushes.White,
            StrokeThickness = 2,
            Tag = sectorData,
            Cursor = Cursors.Hand
        };
        sectorData.Path = path;
        _allSectors.Add(sectorData);
        WheelCanvas.Children.Add(path);
        path.MouseEnter += Sector_MouseEnter;
        path.MouseLeave += Sector_MouseLeave;
        path.MouseLeftButtonDown += Sector_MouseLeftButtonDown;

        double midAngle = (startAngle + endAngle) / 2;
        double textRadius = InnerRadius + (OuterRadius - InnerRadius) * TextRatio;
        double textRadians = ToRad(midAngle - 90);

        double textX = centerX + textRadius * Math.Cos(textRadians);
        double textY = centerY + textRadius * Math.Sin(textRadians);

        TextBlock label = new()
        {
            Text = name,
            Foreground = Brushes.White,
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            IsHitTestVisible = false
        };
        label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(label, textX - label.DesiredSize.Width/2);
        Canvas.SetTop(label, textY - label.DesiredSize.Height/2);

        sectorData.Label = label;
        WheelCanvas.Children.Add(label);
        Panel.SetZIndex(label, 100);
    }
}