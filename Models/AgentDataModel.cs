public class AgentDataModel
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string ImageFile { get; set; } = "";

    public double FaceX { get; set; }
    public double FaceY { get; set; }

    public double FootX { get; set; }
    public double FootY { get; set; }

    public string Description { get; set; } = "";
    public override string ToString()
    {
        return Name;
    }
}