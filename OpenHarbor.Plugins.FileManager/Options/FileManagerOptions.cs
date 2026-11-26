namespace OpenHarbor.Plugins.FileManager.Options;

public sealed class FileManagerOptions
{
    public const string SectionName = "FileManager";

    public List<FileManagerLocation> Locations { get; set; } = [];
}

public sealed class FileManagerLocation
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Path { get; set; } = "";
}
