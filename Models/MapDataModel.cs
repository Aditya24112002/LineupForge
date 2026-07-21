public class MapDataModel
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int SiteCount { get; set; } = 2;

    public string ImageFile { get; set; } = "";

    public string BorderColor { get; set; } = "#FFFFFF";
    public string HoverColor { get; set; } = "#FFA500";
    public string SelectColor { get; set; } = "#00FF00";

    public string Description { get; set; } = "";
    public override string ToString()
    {
        return Name;
    }
}