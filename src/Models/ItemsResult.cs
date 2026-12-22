using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// A non-paginated list result of the shape <c>{ items, total }</c>, returned by
/// <c>formFields.List</c> and <c>formFields.GetValues</c>. Unlike a
/// <see cref="Page{T}"/>, it carries only a flat <see cref="Total"/> count and has
/// no <see cref="PageInfo"/> (these endpoints return every item in one response).
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record ItemsResult<T>
{
    /// <summary>All items in the result.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>The total number of items.</summary>
    [JsonPropertyName("total")]
    public int Total { get; init; }
}
