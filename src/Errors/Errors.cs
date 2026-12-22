using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// The raw error envelope returned by the SignSecure API on any non-2xx response.
/// Deserialized from the response body and surfaced on <see cref="ApiException"/>.
/// </summary>
public sealed record ApiError
{
    /// <summary>Machine-readable error code (e.g. <c>VALIDATION_ERROR</c>, <c>NOT_FOUND</c>).</summary>
    [JsonPropertyName("code")] public string Code { get; init; } = string.Empty;

    /// <summary>Human-readable explanation of what went wrong.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>Structured context whose shape varies by <see cref="Code"/>. May be absent.</summary>
    [JsonPropertyName("details")] public JsonElement? Details { get; init; }

    /// <summary>Unique request identifier for support and correlation.</summary>
    [JsonPropertyName("requestId")] public string RequestId { get; init; } = string.Empty;

    /// <summary>ISO-8601 timestamp of the error.</summary>
    [JsonPropertyName("timestamp")] public DateTimeOffset? Timestamp { get; init; }
}

/// <summary>
/// Base class for every exception the SignSecure SDK throws.
/// </summary>
public class SignSecureException : Exception
{
    /// <summary>Create a new SDK exception.</summary>
    public SignSecureException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Thrown at construction time when the SDK is misconfigured (e.g. no API key).
/// </summary>
public sealed class SignSecureConfigurationException : SignSecureException
{
    /// <summary>Create a configuration exception.</summary>
    public SignSecureConfigurationException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Thrown when the API returns a non-2xx HTTP response. Carries the parsed error
/// envelope fields plus the HTTP status code. Specific subclasses are raised for
/// well-known status codes.
/// </summary>
public class ApiException : SignSecureException
{
    /// <summary>The HTTP status code of the response.</summary>
    public int StatusCode { get; }

    /// <summary>The machine-readable error code from the envelope.</summary>
    public string Code { get; }

    /// <summary>The structured error details, if present (shape varies by <see cref="Code"/>).</summary>
    public JsonElement? Details { get; }

    /// <summary>The request id from the envelope, for support and correlation.</summary>
    public string RequestId { get; }

    /// <summary>The timestamp from the envelope.</summary>
    public DateTimeOffset? Timestamp { get; }

    /// <summary>The raw parsed error envelope, if one was returned.</summary>
    public ApiError? Error { get; }

    /// <summary>Create an API exception from parsed envelope data.</summary>
    public ApiException(
        int statusCode,
        string code,
        string message,
        JsonElement? details,
        string requestId,
        DateTimeOffset? timestamp,
        ApiError? error = null)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
        Details = details;
        RequestId = requestId;
        Timestamp = timestamp;
        Error = error;
    }

    /// <summary>
    /// Convenience accessor: the parsed validation details for a
    /// <c>VALIDATION_ERROR</c>, or <c>null</c> if not applicable / absent.
    /// </summary>
    public ValidationDetails? ValidationDetails()
    {
        if (Details is not { } details || details.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (!details.TryGetProperty("validation", out var validation))
        {
            return null;
        }

        return validation.Deserialize<ValidationDetails>(Serialization.Options);
    }
}

/// <summary>Thrown on HTTP 401 — the API key is missing, invalid, or revoked.</summary>
public sealed class AuthenticationException : ApiException
{
    /// <summary>Create an authentication exception.</summary>
    public AuthenticationException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>Thrown on HTTP 403 that is not a usage-limit breach — the key is disabled, expired, or lacks permissions.</summary>
public sealed class PermissionException : ApiException
{
    /// <summary>Create a permission exception.</summary>
    public PermissionException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>Thrown on HTTP 404 — the requested resource was not found.</summary>
public sealed class NotFoundException : ApiException
{
    /// <summary>Create a not-found exception.</summary>
    public NotFoundException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>Thrown on HTTP 400/422 — request validation failed.</summary>
public sealed class ValidationException : ApiException
{
    /// <summary>Create a validation exception.</summary>
    public ValidationException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>Thrown on HTTP 409 — a conflict such as a duplicate entry or constraint violation.</summary>
public sealed class ConflictException : ApiException
{
    /// <summary>Create a conflict exception.</summary>
    public ConflictException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>
/// Thrown on HTTP 429 or a 403 for an exhausted API-key quota.
/// Only GET requests returning 429 are retried. Exposes
/// <see cref="RetryAfter"/> when the server supplied a <c>Retry-After</c> header.
/// </summary>
public sealed class RateLimitException : ApiException
{
    /// <summary>How long to wait before retrying, if the server indicated it.</summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>Create a rate-limit exception.</summary>
    public RateLimitException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, TimeSpan? retryAfter, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error)
    {
        RetryAfter = retryAfter;
    }
}

/// <summary>Thrown on HTTP 5xx — an unexpected server error. Retryable on GET requests.</summary>
public sealed class ServerException : ApiException
{
    /// <summary>Create a server exception.</summary>
    public ServerException(int statusCode, string code, string message, JsonElement? details, string requestId, DateTimeOffset? timestamp, ApiError? error = null)
        : base(statusCode, code, message, details, requestId, timestamp, error) { }
}

/// <summary>
/// Thrown on a transport-level failure with no HTTP response (connection reset,
/// DNS failure, etc.). Retryable on GET requests.
/// </summary>
public sealed class NetworkException : SignSecureException
{
    /// <summary>Create a network exception.</summary>
    public NetworkException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}

/// <summary>
/// Thrown when a single HTTP attempt exceeds the configured per-request timeout.
/// Retryable on GET requests.
/// </summary>
public sealed class TimeoutException : SignSecureException
{
    /// <summary>Create a timeout exception.</summary>
    public TimeoutException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
