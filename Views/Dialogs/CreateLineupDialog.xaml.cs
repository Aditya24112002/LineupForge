using LineupForge.Data;
using System.Windows;
using LineupForge.Views.ContentManager;
using System.Windows.Controls;

namespace LineupForge.Views.Dialogs;

public partial class CreateLineupDialog : Window
{
    public CreateLineupDialog()
    {
        InitializeComponent();

        WindowStartupLocation = WindowStartupLocation.Manual;
        Left = 0;
        Top = 0;
        Width = 455;
        Height = SystemParameters.WorkArea.Height;

        AddMapButton.Click += AddMapButton_Click;
        AddAgentButton.Click += AddAgentButton_Click;
        AddLineupButton.Click += AddLineupButton_Click;
        DeleteMapButton.Click += DeleteMapButton_Click;
        DeleteAgentButton.Click += DeleteAgentButton_Click;
        DeleteLineupButton.Click += DeleteLineupButton_Click;
    }
    private void AddMapButton_Click(
    object sender, RoutedEventArgs e)
    {
        EditorHost.Content = new AddMapView();
    }
    private void AddAgentButton_Click(
    object sender,RoutedEventArgs e)
    {
        EditorHost.Content = new AddAgentView();
    }
    private void AddLineupButton_Click(
        object sender, RoutedEventArgs e)
    {
        EditorHost.Content = new AddLineupView();
    }

    private void DeleteMapButton_Click(
    object sender, RoutedEventArgs e)
    {
        EditorHost.Content = new DeleteMapView();
    }
    private void DeleteAgentButton_Click(
        object sender, RoutedEventArgs e)
    {
        EditorHost.Content = new DeleteAgentView();
    }
    private void DeleteLineupButton_Click(
        object sender, RoutedEventArgs e)
    {
        EditorHost.Content = new DeleteLineupView();
    }
}
