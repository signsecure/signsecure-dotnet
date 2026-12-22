using System.Net.Http;

namespace SignSecure;

/// <summary>
/// Configuration for a <see cref="SignSecureClient"/>. Defaults match the
/// cross-SDK contract: production base URL, 30&#160;second per-request timeout,
/// and up to 2 retries.
/// </summary>
public sealed class SignSecureClientOptions
{
    /// <summary>The production API base URL (includes the <c>/api/v1</c> prefix).</summary>
    public const string ProductionBaseUrl = "https://api.signpad.signsecure.in/api/v1";

    /// <summary>The local development API base URL.</summary>
    public const string LocalBaseUrl = "http://localhost:3000/api/v1";

    /// <summary>The environment variable consulted for the API key when none is passed.</summary>
    public const string ApiKeyEnvVar = "SIGNSECURE_API_KEY";

    /// <summary>
    /// The API key (format <c>signsecure_xxxxx</c>). If <c>null</c>, the client
    /// falls back to the <c>SIGNSECURE_API_KEY</c> environment variable. If neither
    /// is present, construction throws a <see cref="SignSecureConfigurationException"/>.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>Workspace ID, <c>slug:&lt;slug&gt;</c>, or <c>personal</c>. Omit to use the key's default scope.</summary>
    public string? WorkspaceId { get; set; }

    /// <summary>
    /// The API base URL. A trailing slash is trimmed before joining paths.
    /// Defaults to <see cref="ProductionBaseUrl"/>.
    /// </summary>
    public string BaseUrl { get; set; } = ProductionBaseUrl;

    /// <summary>
    /// The per-request timeout (applies to each individual HTTP attempt, not the
    /// whole retry sequence). Defaults to 30&#160;seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The maximum number of retries per GET request (up to <c>MaxRetries + 1</c> total attempts).
    /// Defaults to 2.
    /// </summary>
    public int MaxRetries { get; set; } = 2;

    /// <summary>
    /// An optional User-Agent suffix. When set, the request User-Agent becomes
    /// <c>signsecure-dotnet/&lt;version&gt; &lt;suffix&gt;</c>. The base token is
    /// always present.
    /// </summary>
    public string? UserAgentSuffix { get; set; }

    /// <summary>
    /// Extra headers merged into every request. Cannot override <c>Authorization</c>.
    /// </summary>
    public IReadOnlyDictionary<string, string>? DefaultHeaders { get; set; }

    /// <summary>
    /// An optional <see cref="HttpClient"/> to use for transport (for testing or
    /// custom handlers). When <c>null</c>, the client creates and owns its own.
    /// The client never mutates a supplied instance's base address or default
    /// headers; per-request headers are set on each request message.
    /// </summary>
    public HttpClient? HttpClient { get; set; }
}
