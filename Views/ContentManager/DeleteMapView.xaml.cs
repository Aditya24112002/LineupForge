using LineupForge.Data;
using LineupForge.Models;
using System.Windows;
using System.Windows.Controls;

namespace LineupForge.Views.ContentManager;

public partial class DeleteMapView : UserControl
{
    public DeleteMapView()
    {
        InitializeComponent();
        LoadMaps();
        DeleteButton.Click += DeleteButton_Click;
    }

    private void LoadMaps()
    {
        MapComboBox.Items.Clear();
        MapsFileModel maps =
            JsonRepository.LoadMaps();

        foreach (var map in maps.Maps)
        {
            MapComboBox.Items.Add(map.Name);
        }
    }

    private void DeleteButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (MapComboBox.SelectedItem is not string mapName)
            return;

        MapsFileModel maps =
            JsonRepository.LoadMaps();

        var map =
            maps.Maps.FirstOrDefault(
                x => x.Name == mapName);

        if (map == null)
            return;

        maps.Maps.Remove(map);

        JsonRepository.SaveMaps(maps);

        MessageBox.Show(
            "Map Deleted");

        LoadMaps();
    }
}