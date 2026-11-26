using OpenHarbor.Plugins.FileManager.Models;

namespace OpenHarbor.Plugins.FileManager.Services;

public interface IFileManagerReader
{
    IReadOnlyList<FileManagerLocationResponse> GetLocations();

    FileManagerListing GetListing(string locationId, string? relativePath);
}
