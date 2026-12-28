using System.Net.Http;
using SignSecure.Resources;

namespace SignSecure;

/// <summary>
/// The top-level SignSecure API client. Construct it with an API key (or set the
/// <c>SIGNSECURE_API_KEY</c> environment variable), then use its resource
/// accessors to call the API. The client owns a shared <see cref="SignSecureTransport"/>
/// that handles auth, retries, timeouts, and error mapping.
/// </summary>
/// <remarks>
/// <para>The client provides resource accessors — <see cref="Health"/>,
/// <see cref="Envelopes"/>, <see cref="Recipients"/>, <see cref="FormFields"/>,
/// <see cref="Templates"/>, <see cref="Credits"/>, and <see cref="Workflows"/> — each wired to the shared
/// <see cref="Transport"/>.</para>
/// </remarks>
public sealed class SignSecureClient : IDisposable
{
    /// <summary>The public semantic version of this SDK.</summary>
    public const string VERSION = "1.2.0";

    /// <summary>The language token used in the User-Agent header.</summary>
    public const string LangId = "dotnet";

    /// <summary>Unauthenticated health-check and API-info operations.</summary>
    public HealthResource Health { get; }

    /// <summary>Envelope operations: create/upload, list, fetch, update, delete, send, status, cancel.</summary>
    public EnvelopesResource Envelopes { get; }

    /// <summary>Recipient operations: add, list, remove, send reminders.</summary>
    public RecipientsResource Recipients { get; }

    /// <summary>Form-field operations: save, list, delete, and read filled values.</summary>
    public FormFieldsResource FormFields { get; }

    /// <summary>Template operations: create/upload, list, fetch, update, delete, create-envelope, duplicate.</summary>
    public TemplatesResource Templates { get; }

    /// <summary>Credit operations: balance, transaction history, usage statistics.</summary>
    public CreditsResource Credits { get; }
    /// <summary>Reusable workflow definitions and launches.</summary>
    public WorkflowsResource Workflows { get; }

    /// <summary>The resolved base URL (trailing slash trimmed).</summary>
    public string BaseUrl { get; }

    /// <summary>The resolved per-request timeout.</summary>
    public TimeSpan Timeout { get; }

    /// <summary>The resolved maximum number of retries.</summary>
    public int MaxRetries { get; }

    /// <summary>The resolved User-Agent header value sent on every request.</summary>
    public string UserAgent { get; }

    /// <summary>
    /// The shared HTTP transport. Resource clients call this to issue
    /// requests. Exposed so custom/advanced callers can reuse the same transport.
    /// </summary>
    public SignSecureTransport Transport { get; }

    /// <summary>
    /// Construct a client with just an API key, using all other defaults. Pass
    /// <c>null</c> to fall back to the <c>SIGNSECURE_API_KEY</c> environment variable.
    /// </summary>
    /// <param name="apiKey">The API key, or <c>null</c> to read the environment variable.</param>
    public SignSecureClient(string? apiKey = null)
        : this(new SignSecureClientOptions { ApiKey = apiKey })
    {
    }

    /// <summary>
    /// Construct a client from full <see cref="SignSecureClientOptions"/>.
    /// </summary>
    /// <param name="options">The client configuration.</param>
    /// <exception cref="SignSecureConfigurationException">
    /// Thrown when no API key is supplied and <c>SIGNSECURE_API_KEY</c> is unset,
    /// or when the base URL is missing/invalid.
    /// </exception>
    public SignSecureClient(SignSecureClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var apiKey = options.ApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = Environment.GetEnvironmentVariable(SignSecureClientOptions.ApiKeyEnvVar);
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new SignSecureConfigurationException(
                $"No API key provided. Pass an apiKey to the client or set the " +
                $"{SignSecureClientOptions.ApiKeyEnvVar} environment variable.");
        }

        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            throw new SignSecureConfigurationException("baseUrl must not be empty.");
        }

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _))
        {
            throw new SignSecureConfigurationException($"baseUrl is not a valid absolute URL: {options.BaseUrl}");
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            throw new SignSecureConfigurationException("timeout must be greater than zero.");
        }

        if (options.MaxRetries < 0)
        {
            throw new SignSecureConfigurationException("maxRetries must not be negative.");
        }

        BaseUrl = options.BaseUrl.TrimEnd('/');
        Timeout = options.Timeout;
        MaxRetries = options.MaxRetries;

        var baseUserAgent = $"signsecure-{LangId}/{VERSION}";
        UserAgent = string.IsNullOrWhiteSpace(options.UserAgentSuffix)
            ? baseUserAgent
            : $"{baseUserAgent} {options.UserAgentSuffix!.Trim()}";

        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (options.DefaultHeaders is not null)
        {
            foreach (var (key, value) in options.DefaultHeaders) headers[key] = value;
        }
        if (options.WorkspaceId is not null)
        {
            headers[SignSecureTransport.WorkspaceHeader] = options.WorkspaceId;
        }

        Transport = new SignSecureTransport(
            apiKey: apiKey!,
            baseUrl: BaseUrl,
            timeout: Timeout,
            maxRetries: MaxRetries,
            userAgent: UserAgent,
            defaultHeaders: headers,
            httpClient: options.HttpClient);

        Health = new HealthResource(Transport);
        Envelopes = new EnvelopesResource(Transport);
        Recipients = new RecipientsResource(Transport);
        FormFields = new FormFieldsResource(Transport);
        Templates = new TemplatesResource(Transport);
        Credits = new CreditsResource(Transport);
        Workflows = new WorkflowsResource(Transport);
    }

    private SignSecureClient(SignSecureClient shared, SignSecureTransport transport)
    {
        BaseUrl = shared.BaseUrl;
        Timeout = shared.Timeout;
        MaxRetries = shared.MaxRetries;
        UserAgent = shared.UserAgent;
        Transport = transport;

        Health = new HealthResource(Transport);
        Envelopes = new EnvelopesResource(Transport);
        Recipients = new RecipientsResource(Transport);
        FormFields = new FormFieldsResource(Transport);
        Templates = new TemplatesResource(Transport);
        Credits = new CreditsResource(Transport);
        Workflows = new WorkflowsResource(Transport);
    }

    /// <summary>
    /// A client that sends <c>Idempotency-Key</c> with every POST, so the same
    /// call can be repeated safely for 24 hours. A repeated request gets the
    /// first answer and does nothing new. Use one key for one action, such as
    /// sending one document, and keep it until that action has succeeded.
    /// </summary>
    /// <remarks>
    /// The returned client uses this client's connections. Dispose only the
    /// original client, after its last use.
    /// </remarks>
    /// <example>
    /// <code>await client.WithIdempotencyKey("order-1042-send").Envelopes.SendAsync(id);</code>
    /// </example>
    /// <param name="key">1 to 255 letters, digits or symbols, without spaces.</param>
    /// <exception cref="SignSecureConfigurationException">Thrown when the key is invalid.</exception>
    public SignSecureClient WithIdempotencyKey(string key) => new(this, Transport.WithIdempotencyKey(key));

    /// <summary>Dispose the underlying transport (and its owned HttpClient, if any).</summary>
    public void Dispose() => Transport.Dispose();
}
