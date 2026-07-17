using LineupForge.Helpers;
using LineupForge.Models;
public static class AgentWheelBuilder
{
    public static List<WheelRing> Build()
    {
        var categories = new List<string> {"Duelist","Controller","Sentinel","Initiator"};

        WheelRing categoryRing = new()
        {
            InnerRatio = 0.01,
            OuterRatio = 0.36,
            TextRatio = 0.5
        };
        WheelRing agentRing = new()
        {
            InnerRatio = 0.40,
            OuterRatio = 0.75,
            TextRatio = 0.5
        };

        foreach (var category in categories)
        {
            categoryRing.Sectors.Add(
                new WheelSectorData
                {
                    Name = category,
                    ShortName = category
            });
        }
        return [categoryRing,agentRing];
    }

    public static WheelRing BuildAgentRing(List<string> agents)
    {
        WheelRing ring = new()
        {
            InnerRatio = 0.40,
            OuterRatio = 0.75,
            TextRatio = 0.5
        };

        foreach (var agent in agents)
        {
            ring.Sectors.Add(
                new WheelSectorData
                {
                    Name = agent,
                    ShortName = agent
                });
        }

        return ring;
    }
}
