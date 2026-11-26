using OpenHarbor.Plugins.CargoHold.Models;

namespace OpenHarbor.Plugins.CargoHold.Services;

public interface IFileManagerReader
{
    IReadOnlyList<FileManagerLocationResponse> GetLocations();

    FileManagerListing GetListing(string locationId, string? relativePath);
}
