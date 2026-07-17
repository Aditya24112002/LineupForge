using LineupForge.Data;
using LineupForge.Helpers;
using LineupForge.Models;
using Microsoft.Win32;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace LineupForge.Views.ContentManager;

public partial class AddAgentView : UserControl
{
    private enum AnchorTarget
    {
        None,
        Face,
        Foot
    }
    private AnchorTarget _activeAnchor = AnchorTarget.None;
    private string? _selectedImagePath;

    private double _faceX;
    private double _faceY;

    private double _footX;
    private double _footY;

    public AddAgentView()
    {
        InitializeComponent();

        AgentImageBrowseButton.Click += AgentImageBrowseButton_Click;
        SaveAgentButton.Click += SaveAgentButton_Click;

        PickFaceButton.Click += PickFaceButton_Click;
        PickFootButton.Click += PickFootButton_Click;
        AgentImagePreview.MouseLeftButtonDown += AgentImagePreview_MouseLeftButtonDown;

        CategoryComboBox.SelectedIndex = 0;
    }

    private void AgentImageBrowseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.webp"
        };

        if (dialog.ShowDialog() != true)
            return;

        _selectedImagePath = dialog.FileName;

        AgentImageTextBox.Text = Path.GetFileName(dialog.FileName);

        AgentImagePreview.Source = new BitmapImage(new Uri(dialog.FileName));
    }

    private void SaveAgentButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AgentNameTextBox.Text))
        {
            MessageBox.Show("Agent Name is required.");

            return;
        }

        if (string.IsNullOrWhiteSpace(AgentIdTextBox.Text))
        {
            MessageBox.Show("Agent ID is required.");

            return;
        }

        if (_selectedImagePath == null)
        {
            MessageBox.Show("Please select an agent image.");

            return;
        }

        AgentsFileModel agents = JsonRepository.LoadAgents();

        string categoryName =((ComboBoxItem)CategoryComboBox.SelectedItem).Content.ToString()!;

        AgentCategoryModel? category = agents.Categories.FirstOrDefault(x => x.Name == categoryName);

        if (category == null)
        {
            category = new AgentCategoryModel
            {
                Name = categoryName
            };

            agents.Categories.Add(category);
        }

        if (category.Agents.Any(
                x => x.Id.Equals(
                    AgentIdTextBox.Text,
                    StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(
                "Agent ID already exists.");

            return;
        }

        string extension =Path.GetExtension(_selectedImagePath);

        string imageFileName =$"{AgentIdTextBox.Text}{extension}";

        string destination =Path.Combine(AppPaths.AgentsFolder,imageFileName);

        File.Copy(_selectedImagePath,destination,true);

        category.Agents.Add(
            new AgentDataModel
            {
                Id = AgentIdTextBox.Text,
                Name = AgentNameTextBox.Text,

                ImageFile = imageFileName,

                FaceX = _faceX,
                FaceY = _faceY,

                FootX = _footX,
                FootY = _footY,

                Description = DescriptionTextBox.Text
            });

        JsonRepository.SaveAgents(agents);

        MessageBox.Show("Agent Saved");

        ResetForm();
    }

    private void PickFaceButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        if (_activeAnchor == AnchorTarget.Face)
        {
            _activeAnchor = AnchorTarget.None;
            Cursor = Cursors.Arrow;
            return;
        }
        _activeAnchor =AnchorTarget.Face;
        Cursor = Cursors.Cross;
    }

    private void PickFootButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        if (_activeAnchor == AnchorTarget.Foot)
        {
            _activeAnchor = AnchorTarget.None;
            Cursor = Cursors.Arrow;
            return;
        }

        _activeAnchor = AnchorTarget.Foot;
        Cursor = Cursors.Cross;
    }

    private void AgentImagePreview_MouseLeftButtonDown(
    object sender,
    MouseButtonEventArgs e)
    {
        if (_activeAnchor == AnchorTarget.None)
            return;

        Point p = e.GetPosition( AgentImagePreview);
        double x = p.X / AgentImagePreview.ActualWidth;
        double y = p.Y / AgentImagePreview.ActualHeight;

        if (_activeAnchor == AnchorTarget.Face)
        {
            _faceX = x;
            _faceY = y;
            FaceAnchorTextBox.Text = $"X = {x:F3}, Y = {y:F3}";
        }
        else
        {
            _footX = x;
            _footY = y;

            FootAnchorTextBox.Text = $"X = {x:F3}, Y = {y:F3}";
        }

        _activeAnchor = AnchorTarget.None;
        Cursor = Cursors.Arrow;
    }

    private void ResetForm()
    {
        CategoryComboBox.SelectedIndex = 0;

        AgentNameTextBox.Clear();
        AgentIdTextBox.Clear();
        AgentImageTextBox.Clear();
        FaceAnchorTextBox.Clear();
        FootAnchorTextBox.Clear();
        DescriptionTextBox.Clear();

        AgentImagePreview.Source = null;
        _selectedImagePath = null;

        _faceX = 0;
        _faceY = 0;

        _footX = 0;
        _footY = 0;

        _activeAnchor = AnchorTarget.None;
        Cursor = Cursors.Arrow;
    }
}