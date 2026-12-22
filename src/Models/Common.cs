using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Pagination metadata returned by paginated list endpoints
/// (<c>envelopes.List</c>, <c>templates.List</c>, <c>credits.ListTransactions</c>,
/// <c>recipients.List</c>).
/// </summary>
public sealed record PageInfo
{
    /// <summary>The current page number (1-indexed).</summary>
    [JsonPropertyName("page")] public int Page { get; init; }

    /// <summary>The page size (items per page).</summary>
    [JsonPropertyName("limit")] public int Limit { get; init; }

    /// <summary>The total number of items across all pages.</summary>
    [JsonPropertyName("total")] public int Total { get; init; }

    /// <summary>The total number of pages.</summary>
    [JsonPropertyName("totalPages")] public int TotalPages { get; init; }

    /// <summary>Whether a next page exists.</summary>
    [JsonPropertyName("hasNext")] public bool HasNext { get; init; }

    /// <summary>Whether a previous page exists.</summary>
    [JsonPropertyName("hasPrevious")] public bool HasPrevious { get; init; }
}

/// <summary>
/// A presigned S3 POST configuration for uploading a file directly to storage.
/// Append all <see cref="Fields"/> to a multipart form first (in order), then
/// append the file last under the field name <c>file</c>, and POST to <see cref="Url"/>.
/// </summary>
public sealed record PresignedPostUpload
{
    /// <summary>The S3 endpoint URL to POST the multipart form to.</summary>
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;

    /// <summary>
    /// Form fields to include in the multipart POST before the file. Append every
    /// entry to the form in iteration order, then the file part named <c>file</c> last.
    /// </summary>
    [JsonPropertyName("fields")] public IReadOnlyDictionary<string, string> Fields { get; init; }
        = new Dictionary<string, string>();
}

/// <summary>
/// A single validation issue from a <c>VALIDATION_ERROR</c> error's details.
/// </summary>
public sealed record ValidationIssue
{
    /// <summary>The dotted path to the offending field (e.g. <c>recipients.0.email</c>).</summary>
    [JsonPropertyName("path")] public string? Path { get; init; }

    /// <summary>A human-readable message for this issue.</summary>
    [JsonPropertyName("message")] public string? Message { get; init; }

    /// <summary>A machine-readable code for this issue (e.g. <c>invalid_type</c>).</summary>
    [JsonPropertyName("code")] public string? Code { get; init; }
}

/// <summary>
/// The <c>validation</c> block found in a <c>VALIDATION_ERROR</c> error's details.
/// </summary>
public sealed record ValidationDetails
{
    /// <summary>Per-field error messages, keyed by field path.</summary>
    [JsonPropertyName("fieldErrors")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>> FieldErrors { get; init; }
        = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>Form-level (non-field) error messages.</summary>
    [JsonPropertyName("formErrors")]
    public IReadOnlyList<string> FormErrors { get; init; } = Array.Empty<string>();

    /// <summary>The individual validation issues.</summary>
    [JsonPropertyName("issues")]
    public IReadOnlyList<ValidationIssue> Issues { get; init; } = Array.Empty<ValidationIssue>();
}
