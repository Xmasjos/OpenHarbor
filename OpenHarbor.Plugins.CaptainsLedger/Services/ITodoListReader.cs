using OpenHarbor.Plugins.CaptainsLedger.Models;

namespace OpenHarbor.Plugins.CaptainsLedger.Services;

public interface ITodoListReader
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);
}