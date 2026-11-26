namespace OpenHarbor.Plugins.CaptainsLedger.Options;

public class TodoOptions
{
    public const string SectionName = "CaptainsLedger";

    public string DatabasePath { get; set; } = Path.Combine("..", "data", "todo.db");
}
