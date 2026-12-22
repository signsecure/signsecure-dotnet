using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Response from the unauthenticated health check.
/// </summary>
public sealed record HealthStatus
{
    /// <summary>The server status (e.g. <c>healthy</c>).</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;

    /// <summary>The server time.</summary>
    [JsonPropertyName("timestamp")] public DateTimeOffset? Timestamp { get; init; }

    /// <summary>The API version.</summary>
    [JsonPropertyName("version")] public string Version { get; init; } = string.Empty;
}

/// <summary>
/// The endpoint map within an <see cref="ApiInfo"/> result.
/// </summary>
public sealed record ApiInfoEndpoints
{
    /// <summary>The envelopes base path.</summary>
    [JsonPropertyName("envelopes")] public string? Envelopes { get; init; }

    /// <summary>The credits base path.</summary>
    [JsonPropertyName("credits")] public string? Credits { get; init; }

    /// <summary>The templates base path.</summary>
    [JsonPropertyName("templates")] public string? Templates { get; init; }

    /// <summary>The e-stamping configuration path.</summary>
    [JsonPropertyName("estamping")] public string? Estamping { get; init; }

    /// <summary>The reusable workflows base path.</summary>
    [JsonPropertyName("workflows")] public string? Workflows { get; init; }

    /// <summary>The reports base path.</summary>
    [JsonPropertyName("reports")] public string? Reports { get; init; }

    /// <summary>Legacy field. Webhook settings are managed in the dashboard.</summary>
    [JsonPropertyName("webhooks")] public string? Webhooks { get; init; }
}

/// <summary>
/// Response from the API info endpoint.
/// </summary>
public sealed record ApiInfo
{
    /// <summary>The API name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The API version.</summary>
    [JsonPropertyName("version")] public string Version { get; init; } = string.Empty;

    /// <summary>The available endpoint base paths.</summary>
    [JsonPropertyName("endpoints")] public ApiInfoEndpoints? Endpoints { get; init; }

    /// <summary>The documentation URL.</summary>
    [JsonPropertyName("documentation")] public string? Documentation { get; init; }
}
