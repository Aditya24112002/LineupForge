using LineupForge.Data;
using LineupForge.Models;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace LineupForge.Views.ContentManager;

public partial class DeleteLineupView : UserControl
{
    private readonly MapsFileModel _maps;
    private readonly AgentsFileModel _agents;
    private LineupDataModel? _selectedLineup;
    private LineupDeletionSnapshot? _lastDeleted;
    private bool _isUpdating;

    public DeleteLineupView()
    {
        InitializeComponent();
        _maps = JsonRepository.LoadMaps();
        _agents = JsonRepository.LoadAgents();

        MapComboBox.SelectionChanged += MapComboBox_SelectionChanged;
        AgentComboBox.SelectionChanged += AgentComboBox_SelectionChanged;
        SiteComboBox.SelectionChanged += SiteComboBox_SelectionChanged;
        EndLocationComboBox.SelectionChanged += EndLocationComboBox_SelectionChanged;
        StartLocationComboBox.SelectionChanged += StartLocationComboBox_SelectionChanged;
        DeleteButton.Click += DeleteButton_Click;
        UndoButton.Click += UndoButton_Click;

        LoadMaps();
        ClearInspector();
    }

    private void LoadMaps()
    {
        _isUpdating = true;
        MapComboBox.Items.Clear();
        foreach (MapDataModel map in _maps.Maps.Where(map => LineupRepository.GetMapIds()
            .Contains(map.Id, StringComparer.OrdinalIgnoreCase)))
            MapComboBox.Items.Add(map);
        _isUpdating = false;
    }

    private void MapComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        ClearBelow(MapComboBox);
        if (MapComboBox.SelectedItem is not MapDataModel map)
            return;

        _isUpdating = true;
        foreach (AgentDataModel agent in _agents.Categories.SelectMany(category => category.Agents)
            .Where(agent => LineupRepository.GetAgentIds(map.Id).Contains(agent.Id, StringComparer.OrdinalIgnoreCase)))
            AgentComboBox.Items.Add(agent);
        _isUpdating = false;
    }

    private void AgentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        ClearBelow(AgentComboBox);
        if (MapComboBox.SelectedItem is not MapDataModel map ||
            AgentComboBox.SelectedItem is not AgentDataModel agent)
            return;

        AddItems(SiteComboBox, LineupRepository.GetSites(map.Id, agent.Id));
    }

    private void SiteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        ClearBelow(SiteComboBox);
        if (!TryGetMapAgentSite(out MapDataModel? map, out AgentDataModel? agent, out string site) ||
            map is null || agent is null)
            return;

        AddItems(EndLocationComboBox, LineupRepository.GetEndLocations(map.Id, agent.Id, site));
    }

    private void EndLocationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        ClearBelow(EndLocationComboBox);
        if (!TryGetMapAgentSite(out MapDataModel? map, out AgentDataModel? agent, out string site) ||
            map is null || agent is null ||
            EndLocationComboBox.SelectedItem is not string endLocation)
            return;

        AddItems(StartLocationComboBox, LineupRepository.GetStartLocations(map.Id, agent.Id, site, endLocation));
    }

    private void StartLocationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        _selectedLineup = null;
        if (TryGetMapAgentSite(out MapDataModel? map, out AgentDataModel? agent, out string site) &&
            map is not null && agent is not null &&
            EndLocationComboBox.SelectedItem is string endLocation &&
            StartLocationComboBox.SelectedItem is string startLocation)
        {
            _selectedLineup = LineupRepository.FindLineup(map.Id, agent.Id, site, endLocation, startLocation);
        }

        UpdateInspector();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedLineup is null)
            return;

        try
        {
            LineupDeleteResult result = LineupRepository.Delete(_selectedLineup);
            _lastDeleted = result.Snapshot;
            UndoButton.IsEnabled = true;
            LoadMaps();
            ClearAllSelections();
            StatusText.Text = result.Warning ?? "Lineup deleted. Use Undo Last Delete to restore it.";
        }
        catch (Exception exception)
        {
            MessageBox.Show($"The lineup could not be deleted.\n\n{exception.Message}",
                "Delete Failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UndoButton_Click(object sender, RoutedEventArgs e)
    {
        if (_lastDeleted is null)
            return;

        try
        {
            LineupRepository.Restore(_lastDeleted);
            _lastDeleted = null;
            UndoButton.IsEnabled = false;
            LoadMaps();
            ClearAllSelections();
            StatusText.Text = "Last deleted lineup restored.";
        }
        catch (Exception exception)
        {
            MessageBox.Show($"The deleted lineup could not be restored.\n\n{exception.Message}",
                "Undo Failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddItems(ComboBox comboBox, IEnumerable<string> values)
    {
        _isUpdating = true;
        comboBox.Items.Clear();
        foreach (string value in values)
            comboBox.Items.Add(value);
        _isUpdating = false;
    }

    private void ClearBelow(ComboBox changedComboBox)
    {
        _isUpdating = true;
        if (changedComboBox == MapComboBox)
            AgentComboBox.Items.Clear();
        if (changedComboBox == MapComboBox || changedComboBox == AgentComboBox)
            SiteComboBox.Items.Clear();
        if (changedComboBox == MapComboBox || changedComboBox == AgentComboBox || changedComboBox == SiteComboBox)
            EndLocationComboBox.Items.Clear();
        if (changedComboBox != StartLocationComboBox)
            StartLocationComboBox.Items.Clear();
        _isUpdating = false;
        ClearInspector();
    }

    private void ClearAllSelections()
    {
        _isUpdating = true;
        MapComboBox.SelectedIndex = -1;
        AgentComboBox.Items.Clear();
        SiteComboBox.Items.Clear();
        EndLocationComboBox.Items.Clear();
        StartLocationComboBox.Items.Clear();
        _isUpdating = false;
        ClearInspector();
    }

    private bool TryGetMapAgentSite(out MapDataModel? map, out AgentDataModel? agent, out string site)
    {
        map = MapComboBox.SelectedItem as MapDataModel;
        agent = AgentComboBox.SelectedItem as AgentDataModel;
        site = SiteComboBox.SelectedItem as string ?? "";
        return map is not null && agent is not null && !string.IsNullOrWhiteSpace(site);
    }

    private void ClearInspector()
    {
        _selectedLineup = null;
        LineupImagePreview.Source = null;
        MissingImageText.Visibility = Visibility.Visible;
        SummaryMapText.Text = "Map: —";
        SummaryAgentText.Text = "Agent: —";
        SummarySiteText.Text = "Site: —";
        SummaryEndText.Text = "End: —";
        SummaryStartText.Text = "Start: —";
        SummaryImageText.Text = "Image: —";
        ImagePathText.Text = "Relative Path: —";
        DescriptionText.Text = "—";
        DeleteButton.IsEnabled = false;
    }

    private void UpdateInspector()
    {
        if (_selectedLineup is null ||
            MapComboBox.SelectedItem is not MapDataModel map ||
            AgentComboBox.SelectedItem is not AgentDataModel agent)
        {
            ClearInspector();
            return;
        }

        SummaryMapText.Text = $"Map: {map.Name}";
        SummaryAgentText.Text = $"Agent: {agent.Name}";
        SummarySiteText.Text = $"Site: {_selectedLineup.Site}";
        SummaryEndText.Text = $"End: {_selectedLineup.EndLocation}";
        SummaryStartText.Text = $"Start: {_selectedLineup.StartLocation}";
        SummaryImageText.Text = $"Image: {Path.GetFileName(_selectedLineup.ImageFile)}";
        ImagePathText.Text = $"Relative Path: {_selectedLineup.ImageFile}";
        DescriptionText.Text = string.IsNullOrWhiteSpace(_selectedLineup.Description) ? "—" : _selectedLineup.Description;
        DeleteButton.IsEnabled = true;
        LoadPreview(_selectedLineup);
    }

    private void LoadPreview(LineupDataModel lineup)
    {
        try
        {
            string imagePath = LineupRepository.GetAbsoluteImagePath(lineup);
            if (!File.Exists(imagePath))
            {
                LineupImagePreview.Source = null;
                MissingImageText.Visibility = Visibility.Visible;
                return;
            }

            BitmapImage image = new();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(imagePath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            LineupImagePreview.Source = image;
            MissingImageText.Visibility = Visibility.Collapsed;
        }
        catch
        {
            LineupImagePreview.Source = null;
            MissingImageText.Visibility = Visibility.Visible;
        }
    }
}
