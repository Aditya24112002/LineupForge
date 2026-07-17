using LineupForge.Data;
using LineupForge.Helpers;
using LineupForge.Models;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LineupForge.Views.ContentManager;

public partial class AddMapView : UserControl
{
    public AddMapView()
    {
        InitializeComponent();
        SaveMapButton.Click += SaveMapButton_Click;
        MapImageBrowseButton.Click += MapImageBrowseButton_Click;
        BorderColorPickerButton.Click += BorderColorPickerButton_Click;
        HoverColorPickerButton.Click += HoverColorPickerButton_Click;
        SelectColorPickerButton.Click += SelectColorPickerButton_Click;
        MapImagePreview.MouseLeftButtonDown += MapImagePreview_MouseLeftButtonDown;
    }
    private enum ColorTarget
    {
        None,
        Border,
        Hover,
        Select
    }
    private ColorTarget _activeColorTarget = ColorTarget.None;
    private string _borderColor = "#FFFFFF";
    private string _hoverColor = "#FFFFFF";
    private string _selectColor = "#FFFFFF";
   
    private string? _selectedImagePath;

    private void SaveMapButton_Click(object sender,RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(MapNameTextBox.Text))
        {
            MessageBox.Show("Map Name is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(MapIdTextBox.Text))
        {
            MessageBox.Show("Map ID is required.");
            return;
        }
        if (_selectedImagePath == null)
        {
            MessageBox.Show("Please select a map image.");
            return;
        }

        MapsFileModel maps = JsonRepository.LoadMaps();

        if (maps.Maps.Any(x => x.Id.Equals(MapIdTextBox.Text,StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Map ID already exists.");
            return;
        }

        string extension = Path.GetExtension(_selectedImagePath);

        string imageFileName = $"{MapIdTextBox.Text}{extension}";

        string destination = Path.Combine(AppPaths.MapsFolder,imageFileName);

        File.Copy(_selectedImagePath,destination,true);

        int siteCount = int.Parse(((ComboBoxItem)SiteCountComboBox.SelectedItem).Content.ToString()!);

        maps.Maps.Add(
        new MapDataModel
        {
            Id = MapIdTextBox.Text,
            Name = MapNameTextBox.Text,

            SiteCount = siteCount,

            ImageFile = imageFileName,

            BorderColor = _borderColor,
            HoverColor = _hoverColor,
            SelectColor = _selectColor,

            Description = DescriptionTextBox.Text
        });

        JsonRepository.SaveMaps(maps);

        MessageBox.Show("Map Saved");

        MapNameTextBox.Clear();
        MapIdTextBox.Clear();

        _borderColor = "#FFFFFF";
        _hoverColor = "#FFFFFF";
        _selectColor = "#FFFFFF";

        BorderColorPreview.Background = Brushes.White;
        HoverColorPreview.Background = Brushes.White;
        SelectColorPreview.Background = Brushes.White;

        MapImageTextBox.Clear();
        DescriptionTextBox.Clear();

        MapImagePreview.Source = null;

        _selectedImagePath = null;
    }
    private void MapImageBrowseButton_Click(object sender,RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.webp"
        };

        if (dialog.ShowDialog() != true)
            return;

        _selectedImagePath = dialog.FileName;
        MapImageTextBox.Text = Path.GetFileName(dialog.FileName);
        MapImagePreview.Source = new BitmapImage(new Uri(dialog.FileName));
    }
    private void BorderColorPickerButton_Click(object sender,RoutedEventArgs e)
    {
        PickerMode(ColorTarget.Border);
    }

    private void HoverColorPickerButton_Click(object sender,RoutedEventArgs e)
    {
        PickerMode(ColorTarget.Hover);
    }

    private void SelectColorPickerButton_Click(object sender,RoutedEventArgs e)
    {
        PickerMode(ColorTarget.Select);
    }

    private void PickerMode(ColorTarget target)
    {
        if (_activeColorTarget == target)
        {
            _activeColorTarget = ColorTarget.None;
            Cursor = Cursors.Arrow;
            return;
        }
        _activeColorTarget =target;
        Cursor = Cursors.Cross;
    }

    private void MapImagePreview_MouseLeftButtonDown(object sender,MouseButtonEventArgs e)
    {
        Cursor = Cursors.Arrow;
        if (_activeColorTarget == ColorTarget.None)
            return;

        Point clickPoint = e.GetPosition(MapImagePreview);

        if (MapImagePreview.Source is not BitmapSource bitmap)
            return;

        double scaleX = bitmap.PixelWidth / MapImagePreview.ActualWidth;
        double scaleY = bitmap.PixelHeight / MapImagePreview.ActualHeight;
        int pixelX = (int)(clickPoint.X * scaleX);
        int pixelY = (int)(clickPoint.Y * scaleY);

        if (pixelX < 0 || pixelY < 0 || pixelX >= bitmap.PixelWidth || pixelY >= bitmap.PixelHeight)
            return;

        byte[] pixels = new byte[4];
        bitmap.CopyPixels(
            new Int32Rect(pixelX, pixelY, 1, 1),
            pixels,
            4,
            0);

        Color color = Color.FromArgb(pixels[3], pixels[2], pixels[1], pixels[0]);

        string hex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";

        Brush brush = new SolidColorBrush(color);

        switch (_activeColorTarget)
        {
            case ColorTarget.Border:
                BorderColorPreview.Background = brush;
                _borderColor = hex;
                break;

            case ColorTarget.Hover:
                HoverColorPreview.Background = brush;
                _hoverColor = hex;
                break;

            case ColorTarget.Select:
                SelectColorPreview.Background = brush;
                _selectColor = hex;
                break;
        }

        _activeColorTarget = ColorTarget.None;
    }
}