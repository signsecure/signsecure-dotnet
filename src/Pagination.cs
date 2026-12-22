using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// A single page of a paginated list response: the <see cref="Items"/> on this
/// page plus the <see cref="PageInfo"/> describing the overall pagination state.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record Page<T>
{
    /// <summary>The items on this page.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>Pagination metadata for the overall result set.</summary>
    [JsonPropertyName("pageInfo")]
    public PageInfo PageInfo { get; init; } = new();
}

/// <summary>
/// Fetches a single page given a 1-indexed page number. Used by
/// <see cref="AutoPager{T}"/> to walk all pages transparently.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="page">The 1-indexed page number to fetch.</param>
/// <param name="cancellationToken">A token to cancel the fetch.</param>
public delegate Task<Page<T>> PageFetcher<T>(int page, CancellationToken cancellationToken);

/// <summary>
/// An asynchronous, self-advancing iterator over every item across all pages of
/// a paginated endpoint. Starts at a given page and advances while
/// <see cref="PageInfo.HasNext"/> is true, re-issuing the same request with the
/// same filters and page size. Errors from any page fetch propagate as thrown
/// exceptions (they are not swallowed).
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class AutoPager<T> : IAsyncEnumerable<T>
{
    private readonly PageFetcher<T> _fetcher;
    private readonly int _startPage;

    /// <summary>
    /// Create an auto-pager.
    /// </summary>
    /// <param name="fetcher">The delegate that fetches a page by number.</param>
    /// <param name="startPage">The 1-indexed page to start from (default 1).</param>
    public AutoPager(PageFetcher<T> fetcher, int startPage = 1)
    {
        _fetcher = fetcher ?? throw new ArgumentNullException(nameof(fetcher));
        _startPage = startPage < 1 ? 1 : startPage;
    }

    /// <summary>Enumerate every item across all pages, one at a time.</summary>
    public async IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        var page = _startPage;
        while (true)
        {
            var result = await _fetcher(page, cancellationToken).ConfigureAwait(false);
            foreach (var item in result.Items)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return item;
            }

            if (!result.PageInfo.HasNext)
            {
                yield break;
            }

            page++;
        }
    }

    /// <summary>
    /// Collect every item across all pages into a single list. Convenience for
    /// callers that prefer eager materialization over streaming.
    /// </summary>
    public async Task<IReadOnlyList<T>> ToListAsync(CancellationToken cancellationToken = default)
    {
        var all = new List<T>();
        await foreach (var item in this.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            all.Add(item);
        }
        return all;
    }
}
