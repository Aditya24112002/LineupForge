namespace LineupForge.Models;

public class SiteDataModel
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public List<EndLocationDataModel> EndLocations { get; set; } = [];
}