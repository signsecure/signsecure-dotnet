using SignSecure.Json;

namespace SignSecure.Resources;

/// <summary>
/// Read-only operations for credits: current balance, transaction history, and
/// usage statistics. Access via <see cref="SignSecureClient.Credits"/>.
/// </summary>
public sealed class CreditsResource
{
    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.Credits"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public CreditsResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Get the current credit balance for the API key's context (personal or
    /// organization). Inspect <see cref="CreditBalance.IsPersonal"/>,
    /// <see cref="CreditBalance.IsOrganizationOwner"/>, and
    /// <see cref="CreditBalance.IsOrganizationMember"/> to interpret the variant.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The current credit balance.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CreditBalance> GetBalanceAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<CreditBalance>(
            HttpVerb.Get, "/credits/balance", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// List credit transactions, filtered and paginated. Returns a single
    /// <see cref="Page{T}"/>; use <see cref="ListTransactionsAllAsync"/> to walk
    /// every page automatically.
    /// </summary>
    /// <param name="parameters">Optional filters and paging (page, limit, type).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>One page of transactions plus pagination metadata.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="ValidationException">A query parameter was invalid (400/422).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Page<CreditTransaction>> ListTransactionsAsync(
        CreditTransactionListParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Page<CreditTransaction>>(
            HttpVerb.Get, "/credits/transactions",
            query: new KeyValuePair<string, string?>[]
            {
                new("page", parameters?.Page?.ToString()),
                new("limit", parameters?.Limit?.ToString()),
                new("type", parameters?.Type?.ToWireString()),
            },
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Auto-paginating variant of <see cref="ListTransactionsAsync"/>: transparently
    /// walks every page and yields each transaction. Enumerate with <c>await foreach</c>.
    /// </summary>
    /// <param name="parameters">Optional filters; <c>Page</c> sets the starting page.</param>
    /// <returns>An async stream over all matching transactions across all pages.</returns>
    /// <remarks>Each underlying page fetch may raise any exception documented on <see cref="ListTransactionsAsync"/>.</remarks>
    public AutoPager<CreditTransaction> ListTransactionsAllAsync(CreditTransactionListParams? parameters = null)
    {
        var baseParams = parameters ?? new CreditTransactionListParams();
        var start = baseParams.Page ?? 1;
        return new AutoPager<CreditTransaction>(
            (page, ct) => ListTransactionsAsync(baseParams with { Page = page }, ct),
            start);
    }

    /// <summary>
    /// Get credit usage statistics for an optional date range.
    /// </summary>
    /// <param name="parameters">Optional inclusive <c>StartDate</c>/<c>EndDate</c> (ISO-8601 dates).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>Total usage plus a per-category breakdown for the period.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="ValidationException">A date parameter was invalid (400/422).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CreditUsage> GetUsageAsync(
        CreditUsageParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<CreditUsage>(
            HttpVerb.Get, "/credits/usage",
            query: new KeyValuePair<string, string?>[]
            {
                new("startDate", parameters?.StartDate),
                new("endDate", parameters?.EndDate),
            },
            cancellationToken: cancellationToken);
    }
}
