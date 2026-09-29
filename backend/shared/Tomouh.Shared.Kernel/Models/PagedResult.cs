using Tomouh.Shared.Kernel.Markups;

namespace Tomouh.Shared.Kernel.Models;

/// <summary>
/// Represents a generic paginated data response containing items and total record count.
/// </summary>
public record PagedResult<T>(IReadOnlyList<T> Items, long TotalCount) : ITotalCountIncluded
{
    public bool Any => Items.Any();
    public bool IsEmpty => !Items.Any();
    public int PageSize => Items.Count;
    long ITotalCountIncluded.TotalCount => TotalCount;

}
