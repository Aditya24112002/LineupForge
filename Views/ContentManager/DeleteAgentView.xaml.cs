using LineupForge.Data;
using LineupForge.Models;
using System.Windows;
using System.Windows.Controls;

namespace LineupForge.Views.ContentManager;

public partial class DeleteAgentView : UserControl
{
    public DeleteAgentView()
    {
        InitializeComponent();

        LoadCategories();

        CategoryComboBox.SelectionChanged +=
            CategoryComboBox_SelectionChanged;

        DeleteButton.Click += DeleteButton_Click;
    }
    private void LoadCategories()
    {
        AgentsFileModel agents =
            JsonRepository.LoadAgents();

        CategoryComboBox.Items.Clear();

        foreach (var category in agents.Categories)
        {
            CategoryComboBox.Items.Add(
                category.Name);
        }
    }
    private void CategoryComboBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
    {
        AgentComboBox.Items.Clear();

        AgentsFileModel agents =
            JsonRepository.LoadAgents();

        string category =
            CategoryComboBox.SelectedItem?.ToString()
            ?? "";

        var categoryModel =
            agents.Categories.FirstOrDefault(
                x => x.Name == category);

        if (categoryModel == null)
            return;

        foreach (var agent in categoryModel.Agents)
        {
            AgentComboBox.Items.Add(
                $"{agent.Id} - {agent.Name}");
        }
    }
    private void DeleteButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem == null ||
            AgentComboBox.SelectedItem == null)
            return;

        string agentDisplay =
            AgentComboBox.SelectedItem.ToString()!;

        string agentId =
            agentDisplay.Split(" - ")[0];

        AgentsFileModel agents =
            JsonRepository.LoadAgents();

        string category =
            CategoryComboBox.SelectedItem.ToString()!;

        var categoryModel =
            agents.Categories.First(
                x => x.Name == category);

        var agent =
            categoryModel.Agents.FirstOrDefault(
                x => x.Id == agentId);

        if (agent == null)
            return;

        categoryModel.Agents.Remove(agent);

        JsonRepository.SaveAgents(agents);

        MessageBox.Show("Agent Deleted");

        CategoryComboBox_SelectionChanged(
            null!, null!);
    }
}