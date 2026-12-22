namespace SignSecure.Resources;

/// <summary>
/// Unauthenticated service metadata operations: a health check and an API info
/// endpoint. Access via <see cref="SignSecureClient.Health"/>.
/// </summary>
public sealed class HealthResource
{
    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.Health"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public HealthResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Check that the API is reachable and healthy. This is the only endpoint that
    /// is called without the <c>Authorization</c> header.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The service health status and version.</returns>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<HealthStatus> CheckAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<HealthStatus>(
            HttpVerb.Get, "/health", requiresAuth: false, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Get API metadata: name, version, endpoint base paths, and documentation URL.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The API info.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<ApiInfo> InfoAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ApiInfo>(
            HttpVerb.Get, "/", cancellationToken: cancellationToken);
    }
}
