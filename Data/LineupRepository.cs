using LineupForge.Helpers;
using LineupForge.Models;
using System.IO;
using System.Text.RegularExpressions;

namespace LineupForge.Data;

/// <summary>
/// Cached lineup queries and atomic persistence for lineup images and metadata.
/// </summary>
public static class LineupRepository
{
    private static LineupsFileModel _cache = new();
    private static bool _isLoaded;

    public static IReadOnlyList<string> GetEndLocationSuggestions(string mapId, string agentId, string site) =>
        GetCached().Lineups
            .Where(lineup => Matches(lineup, mapId, agentId, site))
            .Select(lineup => lineup.EndLocation)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

    public static IReadOnlyList<string> GetStartLocationSuggestions(string mapId, string agentId, string site, string endLocation) =>
        GetCached().Lineups
            .Where(lineup => Matches(lineup, mapId, agentId, site) &&
                string.Equals(lineup.EndLocation, endLocation.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(lineup => lineup.StartLocation)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

    public static string BuildFileName(LineupDataModel lineup, string sourceImagePath)
    {
        string extension = Path.GetExtension(sourceImagePath);
        return string.Join("_", new[]
        {
            NormalizeFilePart(lineup.MapId), NormalizeFilePart(lineup.AgentId),
            NormalizeFilePart(lineup.Site), NormalizeFilePart(lineup.StartLocation),
            NormalizeFilePart(lineup.EndLocation)
        }) + extension;
    }

    public static string BuildRelativeImagePath(LineupDataModel lineup, string sourceImagePath) =>
        Path.Combine(lineup.MapId, lineup.AgentId, BuildFileName(lineup, sourceImagePath))
            .Replace(Path.DirectorySeparatorChar, '/');

    public static LineupDataModel? FindDuplicate(LineupDataModel lineup) => GetCached().Lineups.FirstOrDefault(
        saved => Matches(saved, lineup.MapId, lineup.AgentId, lineup.Site) &&
            string.Equals(saved.EndLocation, lineup.EndLocation, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(saved.StartLocation, lineup.StartLocation, StringComparison.OrdinalIgnoreCase));

    public static IReadOnlyList<string> GetMapIds() => GetCached().Lineups
        .Select(lineup => lineup.MapId)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Order(StringComparer.OrdinalIgnoreCase)
        .ToList();

    public static IReadOnlyList<string> GetAgentIds(string mapId) => GetCached().Lineups
        .Where(lineup => string.Equals(lineup.MapId, mapId, StringComparison.OrdinalIgnoreCase))
        .Select(lineup => lineup.AgentId)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Order(StringComparer.OrdinalIgnoreCase)
        .ToList();

    public static IReadOnlyList<string> GetSites(string mapId, string agentId) => GetCached().Lineups
        .Where(lineup => string.Equals(lineup.MapId, mapId, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(lineup.AgentId, agentId, StringComparison.OrdinalIgnoreCase))
        .Select(lineup => lineup.Site)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Order(StringComparer.OrdinalIgnoreCase)
        .ToList();

    public static IReadOnlyList<string> GetEndLocations(string mapId, string agentId, string site) =>
        GetEndLocationSuggestions(mapId, agentId, site);

    public static IReadOnlyList<string> GetStartLocations(string mapId, string agentId, string site, string endLocation) =>
        GetStartLocationSuggestions(mapId, agentId, site, endLocation);

    public static LineupDataModel? FindLineup(string mapId, string agentId, string site, string endLocation, string startLocation) =>
        GetCached().Lineups.FirstOrDefault(lineup =>
            Matches(lineup, mapId, agentId, site) &&
            string.Equals(lineup.EndLocation, endLocation, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(lineup.StartLocation, startLocation, StringComparison.OrdinalIgnoreCase));

    public static void Save(LineupDataModel lineup, string sourceImagePath, bool replaceDuplicate)
    {
        LineupsFileModel previous = Clone(GetCached());
        List<LineupDataModel> proposedLineups = Clone(previous).Lineups;
        int existingIndex = proposedLineups.FindIndex(saved =>
            Matches(saved, lineup.MapId, lineup.AgentId, lineup.Site) &&
            string.Equals(saved.EndLocation, lineup.EndLocation, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(saved.StartLocation, lineup.StartLocation, StringComparison.OrdinalIgnoreCase));

        if (existingIndex >= 0)
        {
            if (!replaceDuplicate)
                throw new InvalidOperationException("This lineup already exists.");
            proposedLineups[existingIndex] = lineup;
        }
        else
        {
            proposedLineups.Add(lineup);
        }

        string destinationFolder = Path.Combine(AppPaths.LineupsFolder, lineup.MapId, lineup.AgentId);
        Directory.CreateDirectory(destinationFolder);
        string destinationPath = Path.Combine(AppPaths.LineupsFolder, lineup.ImageFile.Replace('/', Path.DirectorySeparatorChar));
        string stagingPath = destinationPath + "." + Guid.NewGuid() + ".tmp";
        LineupsFileModel proposed = new() { Lineups = proposedLineups };

        JsonRepository.SaveLineups(proposed);
        try
        {
            File.Copy(sourceImagePath, stagingPath, true);
            File.Move(stagingPath, destinationPath, true);
        }
        catch
        {
            JsonRepository.SaveLineups(previous);
            throw;
        }
        finally
        {
            if (File.Exists(stagingPath))
                File.Delete(stagingPath);
        }

        ReloadCache();
    }

    public static LineupDeleteResult Delete(LineupDataModel lineup)
    {
        LineupsFileModel previous = Clone(GetCached());
        int lineupIndex = previous.Lineups.FindIndex(saved => IsSameLineup(saved, lineup));
        if (lineupIndex < 0)
            throw new InvalidOperationException("The selected lineup no longer exists.");

        LineupDataModel deletedLineup = CloneLineup(previous.Lineups[lineupIndex]);
        string imagePath = ResolveImagePath(deletedLineup.ImageFile);
        byte[]? imageBytes = File.Exists(imagePath) ? File.ReadAllBytes(imagePath) : null;
        LineupDeletionSnapshot snapshot = new(CloneLineup(deletedLineup), imageBytes, imagePath);

        LineupsFileModel proposed = Clone(previous);
        proposed.Lineups.RemoveAt(lineupIndex);
        JsonRepository.SaveLineups(proposed);

        string? warning = null;
        if (imageBytes is not null)
        {
            try
            {
                File.Delete(imagePath);
            }
            catch (Exception exception)
            {
                warning = $"The lineup record was deleted, but its image could not be removed: {exception.Message}";
            }
        }

        ReloadCache();
        return new LineupDeleteResult(snapshot, warning);
    }

    public static void Restore(LineupDeletionSnapshot snapshot)
    {
        LineupsFileModel previous = Clone(GetCached());
        LineupsFileModel proposed = Clone(previous);
        if (!proposed.Lineups.Any(saved => IsSameLineup(saved, snapshot.Lineup)))
            proposed.Lineups.Add(CloneLineup(snapshot.Lineup));

        JsonRepository.SaveLineups(proposed);
        try
        {
            if (snapshot.ImageBytes is not null && !File.Exists(snapshot.ImagePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(snapshot.ImagePath)!);
                File.WriteAllBytes(snapshot.ImagePath, snapshot.ImageBytes);
            }
        }
        catch
        {
            JsonRepository.SaveLineups(previous);
            throw;
        }

        ReloadCache();
    }

    public static string GetImagePath(LineupSelection selection) => Path.Combine(
        AppPaths.LineupsFolder,
        $"{selection.Map}_{selection.Agent}_{selection.Site}_{selection.StartLocation}_{selection.EndLocation}.png");

    public static string GetAbsoluteImagePath(LineupDataModel lineup) => ResolveImagePath(lineup.ImageFile);

    public static void ReloadCache()
    {
        _cache = JsonRepository.LoadLineups();
        _isLoaded = true;
    }

    private static LineupsFileModel GetCached()
    {
        if (!_isLoaded)
            ReloadCache();
        return _cache;
    }

    private static bool Matches(LineupDataModel lineup, string mapId, string agentId, string site) =>
        string.Equals(lineup.MapId, mapId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(lineup.AgentId, agentId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(lineup.Site, site, StringComparison.OrdinalIgnoreCase);

    private static bool IsSameLineup(LineupDataModel left, LineupDataModel right) =>
        string.Equals(left.MapId, right.MapId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.AgentId, right.AgentId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.Site, right.Site, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.EndLocation, right.EndLocation, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.StartLocation, right.StartLocation, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.ImageFile, right.ImageFile, StringComparison.OrdinalIgnoreCase);

    private static string ResolveImagePath(string relativeImagePath)
    {
        if (Path.IsPathRooted(relativeImagePath))
            throw new InvalidOperationException("Lineup images must use relative paths.");

        string lineupsRoot = Path.GetFullPath(AppPaths.LineupsFolder) + Path.DirectorySeparatorChar;
        string imagePath = Path.GetFullPath(Path.Combine(AppPaths.LineupsFolder,
            relativeImagePath.Replace('/', Path.DirectorySeparatorChar)));
        if (!imagePath.StartsWith(lineupsRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The lineup image path is outside the lineups folder.");

        return imagePath;
    }

    private static string NormalizeFilePart(string value)
    {
        string collapsed = Regex.Replace(value.Trim(), "\\s+", " ");
        string invalid = Regex.Escape(new string(Path.GetInvalidFileNameChars()));
        return Regex.Replace(collapsed, $"[{invalid}]", "").Replace(' ', '_');
    }

    private static LineupsFileModel Clone(LineupsFileModel source) => new()
    {
        Lineups = source.Lineups.Select(CloneLineup).ToList()
    };

    private static LineupDataModel CloneLineup(LineupDataModel lineup) => new()
    {
        MapId = lineup.MapId,
        AgentId = lineup.AgentId,
        Site = lineup.Site,
        EndLocation = lineup.EndLocation,
        StartLocation = lineup.StartLocation,
        ImageFile = lineup.ImageFile,
        Description = lineup.Description
    };
}

public sealed class LineupDeletionSnapshot(LineupDataModel lineup, byte[]? imageBytes, string imagePath)
{
    public LineupDataModel Lineup { get; } = lineup;
    public byte[]? ImageBytes { get; } = imageBytes;
    public string ImagePath { get; } = imagePath;
}

public sealed class LineupDeleteResult(LineupDeletionSnapshot snapshot, string? warning)
{
    public LineupDeletionSnapshot Snapshot { get; } = snapshot;
    public string? Warning { get; } = warning;
}
