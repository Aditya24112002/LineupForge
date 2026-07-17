using LineupForge.Models;

namespace LineupForge.Data;

public static class AgentData
{
    public static readonly List<AgentCategory> Categories =
    [
        new()
        {
            Name = "Duelist",
            Agents =
            [
                "Jett",
                "Reyna",
                "Phoenix",
                "Raze",
                "Yoru",
                "Neon",
                "Iso"
            ]
        },

        new()
        {
            Name = "Controller",
            Agents =
            [
                "Omen",
                "Brimstone",
                "Viper",
                "Harbor",
                "Astra",
                "Clove"
            ]
        },

        new()
        {
            Name = "Initiator",
            Agents =
            [
                "Sova",
                "Fade",
                "Skye",
                "Gekko",
                "KAY/O",
                "Breach"
            ]
        },

        new()
        {
            Name = "Sentinel",
            Agents =
            [
                "Cypher",
                "Killjoy",
                "Sage",
                "Chamber",
                "Vyse"
            ]
        }
    ];

    public static AgentCategory? GetCategory(string name)
    {
        return Categories.FirstOrDefault(x => x.Name == name);
    }
}