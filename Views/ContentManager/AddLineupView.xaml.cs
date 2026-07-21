using LineupForge.Data;
using LineupForge.Models;
using Microsoft.Win32;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LineupForge.Views.ContentManager;

public partial class AddLineupView : UserControl
{
    private MapsFileModel _maps = new();
    private AgentsFileModel _agents = new();
    private string? _selectedImagePath;
    private bool _isRefreshingSuggestions;

    private static readonly HashSet<string> SupportedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff"
    };

    public AddLineupView()
    {
        InitializeComponent();
        LoadMaps();
        LoadAgents();

        MapComboBox.SelectionChanged += MapComboBox_SelectionChanged;
        AgentComboBox.SelectionChanged += AgentComboBox_SelectionChanged;
        EndLocationComboBox.SelectionChanged += LocationFieldChanged;
        StartLocationComboBox.SelectionChanged += LocationFieldChanged;
        EndLocationComboBox.AddHandler(TextBox.TextChangedEvent, new TextChangedEventHandler(LocationTextChanged));
        StartLocationComboBox.AddHandler(TextBox.TextChangedEvent, new TextChangedEventHandler(LocationTextChanged));

        BrowseImageButton.Click += BrowseImageButton_Click;
        PasteImageButton.Click += PasteImageButton_Click;
        CaptureImageButton.Click += CaptureImageButton_Click;
        ClearImageButton.Click += ClearImageButton_Click;
        SaveLineupButton.Click += SaveLineupButton_Click;

        UpdateLiveSummary();
    }

    private void LoadMaps()
    {
        _maps = JsonRepository.LoadMaps();
        MapComboBox.Items.Clear();
        foreach (MapDataModel map in _maps.Maps)
            MapComboBox.Items.Add(map);
    }

    private void LoadAgents()
    {
        _agents = JsonRepository.LoadAgents();
        AgentComboBox.Items.Clear();
        foreach (AgentCategoryModel category in _agents.Categories)
        foreach (AgentDataModel agent in category.Agents)
            AgentComboBox.Items.Add(agent);
    }

    private void MapComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SitePanel.Children.Clear();
        ClearLocations();

        if (MapComboBox.SelectedItem is MapDataModel map)
        {
            for (int i = 0; i < map.SiteCount; i++)
            {
                RadioButton radio = new()
                {
                    Content = ((char)('A' + i)).ToString(),
                    GroupName = "SiteGroup",
                    Margin = new Thickness(0, 0, 15, 0)
                };
                radio.Checked += SiteRadioButton_Checked;
                SitePanel.Children.Add(radio);
            }

            if (SitePanel.Children.Count > 0)
                ((RadioButton)SitePanel.Children[0]).IsChecked = true;
        }

        RefreshSuggestions();
    }

    private void AgentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ClearLocations();
        RefreshSuggestions();
    }

    private void SiteRadioButton_Checked(object sender, RoutedEventArgs e)
    {
        ClearLocations();
        RefreshSuggestions();
    }

    private void LocationFieldChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isRefreshingSuggestions)
            return;

        if (sender == EndLocationComboBox)
            RefreshStartSuggestions();
        UpdateLiveSummary();
    }

    private void LocationTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isRefreshingSuggestions)
            return;

        if (sender == EndLocationComboBox || e.OriginalSource == EndLocationComboBox)
            RefreshStartSuggestions();
        UpdateLiveSummary();
    }

    private void RefreshSuggestions()
    {
        RefreshEndSuggestions();
        RefreshStartSuggestions();
        UpdateLiveSummary();
    }

    private void RefreshEndSuggestions()
    {
        string endText = EndLocationComboBox.Text;
        _isRefreshingSuggestions = true;
        EndLocationComboBox.Items.Clear();

        if (TryGetSelection(out MapDataModel? map, out AgentDataModel? agent, out string site) &&
            map is not null && agent is not null)
        {
            foreach (string location in LineupRepository.GetEndLocationSuggestions(map.Id, agent.Id, site))
                EndLocationComboBox.Items.Add(location);
        }

        EndLocationComboBox.Text = endText;
        _isRefreshingSuggestions = false;
    }

    private void RefreshStartSuggestions()
    {
        string startText = StartLocationComboBox.Text;
        _isRefreshingSuggestions = true;
        StartLocationComboBox.Items.Clear();

        if (TryGetSelection(out MapDataModel? map, out AgentDataModel? agent, out string site) &&
            map is not null && agent is not null &&
            !string.IsNullOrWhiteSpace(EndLocationComboBox.Text))
        {
            foreach (string location in LineupRepository.GetStartLocationSuggestions(
                map.Id, agent.Id, site, NormalizeText(EndLocationComboBox.Text)))
                StartLocationComboBox.Items.Add(location);
        }

        StartLocationComboBox.Text = startText;
        _isRefreshingSuggestions = false;
    }

    private void ClearLocations()
    {
        _isRefreshingSuggestions = true;
        EndLocationComboBox.Items.Clear();
        EndLocationComboBox.Text = "";
        StartLocationComboBox.Items.Clear();
        StartLocationComboBox.Text = "";
        _isRefreshingSuggestions = false;
    }

    private void BrowseImageButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff"
        };
        if (dialog.ShowDialog() == true)
            TryLoadPreviewImage(dialog.FileName);
    }

    private void PasteImageButton_Click(object sender, RoutedEventArgs e)
    {
        if (!Clipboard.ContainsImage() || Clipboard.GetImage() is not BitmapSource bitmap)
        {
            MessageBox.Show("Clipboard does not contain an image.");
            return;
        }

        string tempFolder = Path.Combine(Path.GetTempPath(), "LineupForge");
        Directory.CreateDirectory(tempFolder);
        string tempFile = Path.Combine(tempFolder, Guid.NewGuid() + ".png");
        using FileStream stream = new(tempFile, FileMode.Create);
        PngBitmapEncoder encoder = new();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        encoder.Save(stream);

        if (TryLoadPreviewImage(tempFile))
            LineupImageTextBox.Text = "Clipboard Image";
    }

    private void CaptureImageButton_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Capture mode will be implemented next.");

    private void ImageBorder_DragEnter(object sender, DragEventArgs e)
    {
        if (!TryGetImageFile(e, out _))
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        e.Effects = DragDropEffects.Copy;
        ImageBorder.BorderBrush = Brushes.DodgerBlue;
        ImageBorder.BorderThickness = new Thickness(3);
        DropHintText.Text = "⬇\nRelease to Import Image";
        e.Handled = true;
    }

    private void ImageBorder_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = TryGetImageFile(e, out _) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void ImageBorder_DragLeave(object sender, DragEventArgs e)
    {
        ResetDropBorder();
        e.Handled = true;
    }

    private void ImageBorder_Drop(object sender, DragEventArgs e)
    {
        ResetDropBorder();
        if (!TryGetImageFile(e, out string file))
        {
            MessageBox.Show("Please drop a valid image.");
            e.Handled = true;
            return;
        }

        TryLoadPreviewImage(file);
        e.Handled = true;
    }

    private void SaveLineupButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryBuildLineup(out LineupDataModel? lineup, out string errorMessage) || lineup is null)
        {
            MessageBox.Show(errorMessage);
            return;
        }

        LineupDataModel? duplicate = LineupRepository.FindDuplicate(lineup);
        bool replaceDuplicate = false;
        if (duplicate is not null)
        {
            MessageBoxResult response = MessageBox.Show(
                $"A lineup already exists.\n\nMap: {MapComboBox.SelectedItem}\n\nAgent: {AgentComboBox.SelectedItem}\n\n" +
                $"Site: {lineup.Site}\n\nEnd: {lineup.EndLocation}\n\nStart: {lineup.StartLocation}\n\nReplace it?",
                "Duplicate Lineup", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (response != MessageBoxResult.Yes)
                return;
            replaceDuplicate = true;
        }

        try
        {
            LineupRepository.Save(lineup, _selectedImagePath!, replaceDuplicate);
            MessageBox.Show($"✔ Lineup saved successfully.\n\n{Path.GetFileName(lineup.ImageFile)}", "Lineup Saved");
            ResetForm();
            RefreshSuggestions();
        }
        catch (Exception exception)
        {
            MessageBox.Show($"The lineup could not be saved.\n\n{exception.Message}", "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool TryBuildLineup(out LineupDataModel? lineup, out string errorMessage)
    {
        lineup = null;
        errorMessage = "";
        if (MapComboBox.SelectedItem is not MapDataModel map)
        {
            errorMessage = "Please select a map.";
            return false;
        }
        if (AgentComboBox.SelectedItem is not AgentDataModel agent)
        {
            errorMessage = "Please select an agent.";
            return false;
        }
        string site = GetSelectedSite();
        if (string.IsNullOrWhiteSpace(site))
        {
            errorMessage = "Please select a site.";
            return false;
        }
        string end = NormalizeText(EndLocationComboBox.Text);
        if (string.IsNullOrWhiteSpace(end))
        {
            errorMessage = "Please enter an end location.";
            return false;
        }
        string start = NormalizeText(StartLocationComboBox.Text);
        if (string.IsNullOrWhiteSpace(start))
        {
            errorMessage = "Please enter a start location.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(_selectedImagePath) || !File.Exists(_selectedImagePath))
        {
            errorMessage = "Please select an image.";
            return false;
        }

        lineup = new LineupDataModel
        {
            MapId = map.Id,
            AgentId = agent.Id,
            Site = site,
            EndLocation = end,
            StartLocation = start,
            Description = DescriptionTextBox.Text.Trim()
        };
        lineup.ImageFile = LineupRepository.BuildRelativeImagePath(lineup, _selectedImagePath);
        return true;
    }

    private bool TryGetSelection(out MapDataModel? map, out AgentDataModel? agent, out string site)
    {
        map = MapComboBox.SelectedItem as MapDataModel;
        agent = AgentComboBox.SelectedItem as AgentDataModel;
        site = GetSelectedSite();
        return map is not null && agent is not null && !string.IsNullOrWhiteSpace(site);
    }

    private string GetSelectedSite() => SitePanel.Children.OfType<RadioButton>()
        .FirstOrDefault(radio => radio.IsChecked == true)?.Content?.ToString() ?? "";

    private void UpdateLiveSummary()
    {
        string map = (MapComboBox.SelectedItem as MapDataModel)?.Name ?? "—";
        string agent = (AgentComboBox.SelectedItem as AgentDataModel)?.Name ?? "—";
        string site = GetSelectedSite();
        string end = NormalizeText(EndLocationComboBox.Text);
        string start = NormalizeText(StartLocationComboBox.Text);
        SummaryMapText.Text = $"Map          {map}";
        SummaryAgentText.Text = $"Agent        {agent}";
        SummarySiteText.Text = $"Site         {(string.IsNullOrWhiteSpace(site) ? "—" : site)}";
        SummaryEndText.Text = $"End          {(string.IsNullOrWhiteSpace(end) ? "—" : end)}";
        SummaryStartText.Text = $"Start        {(string.IsNullOrWhiteSpace(start) ? "—" : start)}";
        SummaryImageText.Text = $"Image        {(_selectedImagePath is not null && File.Exists(_selectedImagePath) ? "✓" : "—")}";

        if (TryBuildLineup(out LineupDataModel? lineup, out _))
            SummaryOutputText.Text = $"Image Path\n{lineup!.ImageFile}";
        else
            SummaryOutputText.Text = "Image Path\n—";
    }

    private bool TryLoadPreviewImage(string imagePath)
    {
        try
        {
            BitmapImage image = new();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(imagePath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();

            _selectedImagePath = imagePath;
            LineupImageTextBox.Text = Path.GetFileName(imagePath);
            LineupImagePreview.Source = image;
            DropHintText.Visibility = Visibility.Collapsed;
            ClearImageButton.IsEnabled = true;
            UpdateLiveSummary();
            return true;
        }
        catch (Exception)
        {
            MessageBox.Show("The selected file could not be loaded as an image.");
            return false;
        }
    }

    private static bool TryGetImageFile(DragEventArgs e, out string imagePath)
    {
        imagePath = string.Empty;
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files)
            return false;

        string? candidate = files.FirstOrDefault(file =>
            File.Exists(file) && SupportedImageExtensions.Contains(Path.GetExtension(file)));
        if (candidate is null)
            return false;

        imagePath = candidate;
        return true;
    }

    private void ClearImageButton_Click(object sender, RoutedEventArgs e) => ClearImage();

    private void ClearImage()
    {
        _selectedImagePath = null;
        LineupImageTextBox.Clear();
        LineupImagePreview.Source = null;
        DropHintText.Visibility = Visibility.Visible;
        ClearImageButton.IsEnabled = false;
        ResetDropBorder();
        UpdateLiveSummary();
    }

    private void ResetDropBorder()
    {
        ImageBorder.BorderBrush = Brushes.LightGray;
        ImageBorder.BorderThickness = new Thickness(1);
        DropHintText.Text = "📷\nDrag & Drop Image Here";
    }

    private void ResetForm()
    {
        _isRefreshingSuggestions = true;
        MapComboBox.SelectedIndex = -1;
        AgentComboBox.SelectedIndex = -1;
        SitePanel.Children.Clear();
        EndLocationComboBox.Items.Clear();
        EndLocationComboBox.Text = "";
        StartLocationComboBox.Items.Clear();
        StartLocationComboBox.Text = "";
        DescriptionTextBox.Clear();
        _isRefreshingSuggestions = false;
        ClearImage();
        UpdateLiveSummary();
    }

    private static string NormalizeText(string value) => Regex.Replace(value.Trim(), "\\s+", " ");
}
