namespace OpenHarbor.Plugins.FileManager.Models;

public sealed record FileManagerEntry(string Name, bool IsDirectory, long? Size, DateTimeOffset? LastModified);

public sealed record FileManagerLocationResponse(string Id, string Name);

public sealed record FileManagerListing(string LocationId, string LocationName, string Path, IReadOnlyList<FileManagerEntry> Entries);
