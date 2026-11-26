using OpenHarbor.Plugins.CargoHold.Models;
using OpenHarbor.Plugins.CargoHold.Options;

namespace OpenHarbor.Plugins.CargoHold.Services;

public sealed class FileManagerReader(FileManagerOptions options) : IFileManagerReader
{
    private readonly IReadOnlyList<AllowedLocation> _locations = options.Locations
        .Where(location => !string.IsNullOrWhiteSpace(location.Id) && !string.IsNullOrWhiteSpace(location.Name) && !string.IsNullOrWhiteSpace(location.Path))
        .Select(location => new AllowedLocation(location.Id, location.Name, Path.GetFullPath(location.Path)))
        .ToArray();

    public IReadOnlyList<FileManagerLocationResponse> GetLocations() =>
        _locations.OrderBy(location => location.Name, StringComparer.OrdinalIgnoreCase)
            .Select(location => new FileManagerLocationResponse(location.Id, location.Name)).ToArray();

    public FileManagerListing GetListing(string locationId, string? relativePath)
    {
        var location = _locations.FirstOrDefault(candidate => candidate.Id == locationId)
            ?? throw new FileManagerNotFoundException();
        var segments = (relativePath ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Any(segment => segment is "." or ".." || segment.Contains('\\') || Path.IsPathRooted(segment)))
            throw new FileManagerNotFoundException();

        var currentPath = location.RootPath;
        foreach (var segment in segments)
        {
            currentPath = Path.Combine(currentPath, segment);
            if (File.GetAttributes(currentPath).HasFlag(FileAttributes.ReparsePoint))
                throw new FileManagerNotFoundException();
        }

        if (!Directory.Exists(currentPath))
            throw new FileManagerNotFoundException();

        var entries = Directory.EnumerateFileSystemEntries(currentPath)
            .Select(path => new FileInfo(path))
            .Where(info => !info.Attributes.HasFlag(FileAttributes.ReparsePoint))
            .Select(info => new FileManagerEntry(
                info.Name,
                info.Attributes.HasFlag(FileAttributes.Directory),
                info.Attributes.HasFlag(FileAttributes.Directory) ? null : TryGetSize(info),
                TryGetLastModified(info)))
            .OrderByDescending(entry => entry.IsDirectory)
            .ThenBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return new FileManagerListing(location.Id, location.Name, string.Join('/', segments), entries);
    }

    private static long? TryGetSize(FileInfo info)
    {
        try { return info.Length; }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    private static DateTimeOffset? TryGetLastModified(FileInfo info)
    {
        try { return info.LastWriteTimeUtc; }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    private sealed record AllowedLocation(string Id, string Name, string RootPath);
}

public sealed class FileManagerNotFoundException : Exception { }
