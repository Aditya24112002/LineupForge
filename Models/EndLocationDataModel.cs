namespace LineupForge.Models;

public class EndLocationDataModel
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public List<StartLocationDataModel> StartLocations { get; set; } = [];
}