using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SignSecure;

/// <summary>
/// Describes an HTTP method for a transport request without depending on the
/// <see cref="HttpMethod"/> type at call sites.
/// </summary>
public enum HttpVerb
{
    /// <summary>HTTP GET.</summary>
    Get,

    /// <summary>HTTP POST.</summary>
    Post,

    /// <summary>HTTP PATCH.</summary>
    Patch,

    /// <summary>HTTP DELETE.</summary>
    Delete,
}

/// <summary>
/// The shared HTTP transport used by every resource client. Builds requests
/// (auth, User-Agent, Accept, JSON body), retries GET requests on HTTP 429,
/// 5xx, network and timeout errors with exponential backoff and jitter,
/// honors <c>Retry-After</c>, decodes JSON responses, and maps error
/// envelopes to the typed exception hierarchy.
/// </summary>
public sealed class SignSecureTransport : IDisposable
{
    internal const string WorkspaceHeader = "X-SignSecure-Workspace-Id";
    private const double BaseDelaySeconds = 0.5;
    private const double MaxDelaySeconds = 8.0;

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly TimeSpan _timeout;
    private readonly int _maxRetries;
    private readonly string _userAgent;
    private readonly IReadOnlyDictionary<string, string> _defaultHeaders;
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly string? _idempotencyKey;
    private readonly Random _random = new();

    /// <summary>
    /// Create a transport from validated configuration. Prefer constructing a
    /// <see cref="SignSecureClient"/>, which builds this for you.
    /// </summary>
    public SignSecureTransport(
        string apiKey,
        string baseUrl,
        TimeSpan timeout,
        int maxRetries,
        string userAgent,
        IReadOnlyDictionary<string, string> defaultHeaders,
        HttpClient? httpClient)
    {
        _apiKey = apiKey;
        _baseUrl = baseUrl.TrimEnd('/');
        _timeout = timeout;
        _maxRetries = Math.Max(0, maxRetries);
        _userAgent = userAgent;
        foreach (var (key, value) in defaultHeaders)
        {
            if (key.Equals(WorkspaceHeader, StringComparison.OrdinalIgnoreCase)
                && (string.IsNullOrEmpty(value) || value == "slug:" || value.Any(ch => ch < '!' || ch > '~' || ch == ',')))
            {
                throw new SignSecureConfigurationException("Expected a workspace ID, slug:<slug>, or personal.");
            }
        }
        _defaultHeaders = defaultHeaders;

        if (httpClient is null)
        {
            _httpClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            {
                // Effectively disable HttpClient's own timeout; the transport
                // enforces per-attempt timeouts via a linked CancellationToken.
                Timeout = System.Threading.Timeout.InfiniteTimeSpan,
            };
            _ownsHttpClient = true;
        }
        else
        {
            _httpClient = httpClient;
            _ownsHttpClient = false;
        }
    }

    private SignSecureTransport(SignSecureTransport shared, string idempotencyKey)
    {
        _apiKey = shared._apiKey;
        _baseUrl = shared._baseUrl;
        _timeout = shared._timeout;
        _maxRetries = shared._maxRetries;
        _userAgent = shared._userAgent;
        _defaultHeaders = shared._defaultHeaders;
        _httpClient = shared._httpClient;
        _ownsHttpClient = false;
        _idempotencyKey = idempotencyKey;
    }

    /// <summary>
    /// The same transport, sending <c>Idempotency-Key</c> with every POST. It
    /// uses this transport's <see cref="HttpClient"/> and does not dispose it.
    /// </summary>
    /// <param name="key">1 to 255 letters, digits or symbols, without spaces.</param>
    /// <exception cref="SignSecureConfigurationException">Thrown when the key is invalid.</exception>
    public SignSecureTransport WithIdempotencyKey(string key)
    {
        if (string.IsNullOrEmpty(key) || key.Length > 255 || key.Any(ch => ch < '!' || ch > '~'))
        {
            throw new SignSecureConfigurationException(
                "An idempotency key must be 1 to 255 letters, digits or symbols, without spaces.");
        }
        return new SignSecureTransport(this, key);
    }

    /// <summary>
    /// Send a request expecting a JSON body of type <typeparamref name="TResponse"/>.
    /// </summary>
    /// <typeparam name="TResponse">The response model type.</typeparam>
    /// <param name="verb">The HTTP method.</param>
    /// <param name="path">The path relative to the base URL (e.g. <c>/envelopes</c>).</param>
    /// <param name="query">Optional query parameters (null values are skipped).</param>
    /// <param name="body">Optional request body, serialized as JSON.</param>
    /// <param name="requiresAuth">Whether to send the Authorization header (false only for the health check).</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    public async Task<TResponse> SendAsync<TResponse>(
        HttpVerb verb,
        string path,
        IReadOnlyList<KeyValuePair<string, string?>>? query = null,
        object? body = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendRawAsync(verb, path, query, body, requiresAuth, cancellationToken)
            .ConfigureAwait(false);

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        if (stream.CanSeek && stream.Length == 0)
        {
            // Some 200s (rare) may have an empty body; return default.
            return default!;
        }

        try
        {
            var result = await JsonSerializer.DeserializeAsync<TResponse>(
                stream, Serialization.Options, cancellationToken).ConfigureAwait(false);
            return result!;
        }
        catch (JsonException ex)
        {
            throw new SignSecureException(
                $"Failed to deserialize response body into {typeof(TResponse).Name}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Send a request that returns no body (e.g. a 204 No Content DELETE).
    /// </summary>
    public async Task SendNoContentAsync(
        HttpVerb verb,
        string path,
        IReadOnlyList<KeyValuePair<string, string?>>? query = null,
        object? body = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendRawAsync(verb, path, query, body, requiresAuth, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Send a request and return the raw successful <see cref="HttpResponseMessage"/>.
    /// Applies the full retry policy and error mapping; the caller owns and must
    /// dispose the returned message.
    /// </summary>
    public async Task<HttpResponseMessage> SendRawAsync(
        HttpVerb verb,
        string path,
        IReadOnlyList<KeyValuePair<string, string?>>? query,
        object? body,
        bool requiresAuth,
        CancellationToken cancellationToken)
    {
        var uri = BuildUri(path, query);
        byte[]? payload = body is null ? null : JsonSerializer.SerializeToUtf8Bytes(body, Serialization.Options);

        Exception? lastError = null;

        var maxRetries = verb == HttpVerb.Get ? _maxRetries : 0;
        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            HttpResponseMessage? response = null;
            try
            {
                using var request = BuildRequest(verb, uri, payload, requiresAuth);
                response = await SendOnceAsync(request, cancellationToken).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                // Non-2xx: map to a typed exception.
                var exception = await MapErrorAsync(response, cancellationToken).ConfigureAwait(false);
                response.Dispose();

                if (attempt < maxRetries && IsRetryable(exception))
                {
                    lastError = exception;
                    await DelayAsync(attempt, RetryAfterOf(exception), cancellationToken).ConfigureAwait(false);
                    continue;
                }

                throw exception;
            }
            catch (SignSecure.TimeoutException tex)
            {
                response?.Dispose();
                lastError = tex;
                if (attempt < maxRetries)
                {
                    await DelayAsync(attempt, null, cancellationToken).ConfigureAwait(false);
                    continue;
                }
                throw;
            }
            catch (NetworkException nex)
            {
                response?.Dispose();
                lastError = nex;
                if (attempt < maxRetries)
                {
                    await DelayAsync(attempt, null, cancellationToken).ConfigureAwait(false);
                    continue;
                }
                throw;
            }
        }

        // Should be unreachable, but surface the last error defensively.
        throw lastError ?? new SignSecureException("Request failed after exhausting retries.");
    }

    private async Task<HttpResponseMessage> SendOnceAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_timeout);

        try
        {
            return await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // The linked token fired due to our timeout, not the caller's cancellation.
            throw new SignSecure.TimeoutException(
                $"The request to {request.RequestUri} exceeded the {_timeout.TotalSeconds:0.#}s timeout.");
        }
        catch (HttpRequestException ex)
        {
            throw new NetworkException($"Network error contacting {request.RequestUri}: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new NetworkException($"I/O error contacting {request.RequestUri}: {ex.Message}", ex);
        }
    }

    private HttpRequestMessage BuildRequest(HttpVerb verb, Uri uri, byte[]? payload, bool requiresAuth)
    {
        var request = new HttpRequestMessage(ToHttpMethod(verb), uri);

        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);

        // The API keeps the answer to a POST only. Other methods are not affected.
        var idempotencyKey = verb == HttpVerb.Post ? _idempotencyKey : null;

        foreach (var header in _defaultHeaders)
        {
            if (idempotencyKey is not null && header.Key.Equals("Idempotency-Key", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase)
                || header.Key.Equals("X-API-Key", StringComparison.OrdinalIgnoreCase)
                || (!requiresAuth && header.Key.Equals(WorkspaceHeader, StringComparison.OrdinalIgnoreCase)))
            {
                continue; // never allow overriding auth
            }
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (idempotencyKey is not null)
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        }

        if (requiresAuth)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        if (payload is not null)
        {
            request.Content = new ByteArrayContent(payload);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        }

        return request;
    }

    private Uri BuildUri(string path, IReadOnlyList<KeyValuePair<string, string?>>? query)
    {
        var normalizedPath = path.StartsWith('/') ? path : "/" + path;
        var sb = new StringBuilder(_baseUrl);
        sb.Append(normalizedPath);

        if (query is { Count: > 0 })
        {
            var first = true;
            foreach (var kv in query)
            {
                if (kv.Value is null)
                {
                    continue;
                }
                sb.Append(first ? '?' : '&');
                first = false;
                sb.Append(Uri.EscapeDataString(kv.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(kv.Value));
            }
        }

        return new Uri(sb.ToString(), UriKind.Absolute);
    }

    private async Task<ApiException> MapErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var status = (int)response.StatusCode;
        ApiError? error = null;
        var rawBody = string.Empty;

        try
        {
            rawBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(rawBody))
            {
                error = JsonSerializer.Deserialize<ApiError>(rawBody, Serialization.Options);
            }
        }
        catch (JsonException)
        {
            // Non-JSON error body; fall through with a synthesized error.
        }

        var code = error?.Code ?? string.Empty;
        var message = string.IsNullOrEmpty(error?.Message)
            ? $"HTTP {status} error"
            : error!.Message;
        var details = error?.Details;
        var requestId = error?.RequestId ?? string.Empty;
        var timestamp = error?.Timestamp;

        var retryAfter = ParseRetryAfter(response);

        // 403 usage-limit breach is folded into rate limiting by this platform.
        var isUsageLimit = status == 403
            && (code == "FORBIDDEN")
            && message.Contains("usage limit", StringComparison.OrdinalIgnoreCase);

        return status switch
        {
            400 or 422 => new ValidationException(status, code, message, details, requestId, timestamp, error),
            401 => new AuthenticationException(status, code, message, details, requestId, timestamp, error),
            403 when isUsageLimit => new RateLimitException(status, code, message, details, requestId, timestamp, retryAfter, error),
            403 => new PermissionException(status, code, message, details, requestId, timestamp, error),
            404 => new NotFoundException(status, code, message, details, requestId, timestamp, error),
            409 => new ConflictException(status, code, message, details, requestId, timestamp, error),
            429 => new RateLimitException(status, code, message, details, requestId, timestamp, retryAfter, error),
            >= 500 => new ServerException(status, code, message, details, requestId, timestamp, error),
            _ => new ApiException(status, code, message, details, requestId, timestamp, error),
        };
    }

    private static bool IsRetryable(ApiException exception) =>
        exception is RateLimitException { StatusCode: 429 } or ServerException;

    private static TimeSpan? RetryAfterOf(ApiException exception) =>
        exception is RateLimitException rle ? rle.RetryAfter : null;

    private static TimeSpan? ParseRetryAfter(HttpResponseMessage response)
    {
        var ra = response.Headers.RetryAfter;
        if (ra is null)
        {
            return null;
        }

        if (ra.Delta is { } delta)
        {
            return delta;
        }

        if (ra.Date is { } date)
        {
            var wait = date - DateTimeOffset.UtcNow;
            return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
        }

        return null;
    }

    private async Task DelayAsync(int attempt, TimeSpan? retryAfter, CancellationToken cancellationToken)
    {
        // Exponential backoff with full jitter: random(0, base * 2^attempt), capped.
        var ceiling = Math.Min(MaxDelaySeconds, BaseDelaySeconds * Math.Pow(2, attempt));
        double jittered;
        lock (_random)
        {
            jittered = _random.NextDouble() * ceiling;
        }

        var computed = TimeSpan.FromSeconds(jittered);

        // Retry-After (when present) is a floor: wait at least that long.
        var delay = retryAfter is { } ra && ra > computed ? ra : computed;

        if (delay > TimeSpan.Zero)
        {
            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }
    }

    private static HttpMethod ToHttpMethod(HttpVerb verb) => verb switch
    {
        HttpVerb.Get => HttpMethod.Get,
        HttpVerb.Post => HttpMethod.Post,
        HttpVerb.Patch => HttpMethod.Patch,
        HttpVerb.Delete => HttpMethod.Delete,
        _ => throw new ArgumentOutOfRangeException(nameof(verb), verb, "Unsupported HTTP verb."),
    };

    /// <summary>
    /// Upload a file to a presigned S3 POST endpoint using multipart/form-data.
    /// Appends every field from <paramref name="upload"/> first (in order), then
    /// the file part named <c>file</c> last. Sends no Authorization header (the
    /// request targets S3, not the SignSecure API). Expects an S3 <c>204</c>.
    /// </summary>
    /// <param name="upload">The presigned upload configuration.</param>
    /// <param name="fileContent">The raw file bytes.</param>
    /// <param name="fileName">The file name to send in the file part.</param>
    /// <param name="contentType">The file content type (defaults to <c>application/pdf</c>).</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    public async Task UploadToPresignedPostAsync(
        PresignedPostUpload upload,
        byte[] fileContent,
        string fileName,
        string contentType = "application/pdf",
        CancellationToken cancellationToken = default)
    {
        using var form = new MultipartFormDataContent();
        foreach (var field in upload.Fields)
        {
            form.Add(new StringContent(field.Value), field.Key);
        }

        var fileBytes = new ByteArrayContent(fileContent);
        fileBytes.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(fileBytes, "file", fileName);

        using var request = new HttpRequestMessage(HttpMethod.Post, upload.Url) { Content = form };

        HttpResponseMessage response;
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_timeout);
        try
        {
            response = await _httpClient.SendAsync(request, timeoutCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new SignSecure.TimeoutException(
                $"The upload to {upload.Url} exceeded the {_timeout.TotalSeconds:0.#}s timeout.");
        }
        catch (HttpRequestException ex)
        {
            throw new NetworkException($"Network error uploading to {upload.Url}: {ex.Message}", ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                throw new NetworkException(
                    $"File upload to S3 failed with HTTP {(int)response.StatusCode}. " +
                    $"The envelope/template was created but the file was not uploaded; " +
                    $"re-mint the upload URL and retry. S3 response: {Truncate(body, 500)}");
            }
        }
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max] + "…";

    /// <summary>Dispose the owned <see cref="HttpClient"/>, if any.</summary>
    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
