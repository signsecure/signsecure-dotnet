namespace SignSecure.Resources;

/// <summary>
/// Operations for managing an envelope's recipients: add, list, remove, and send
/// reminders. Access via <see cref="SignSecureClient.Recipients"/>.
/// </summary>
public sealed class RecipientsResource
{
    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.Recipients"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public RecipientsResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Add recipients to an envelope. Set <see cref="AddRecipientsRequest.ReplaceExisting"/>
    /// to replace the current recipients rather than append.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="request">The recipients to add.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The added recipients with their server-assigned ids.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ValidationException">The recipients failed validation (400/422).</exception>
    /// <exception cref="ConflictException">Recipients cannot be edited in the envelope's current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<AddRecipientsResponse> AddAsync(
        string envelopeId,
        AddRecipientsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<AddRecipientsResponse>(
            HttpVerb.Post, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/recipients",
            body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// List all recipients on an envelope. Returns a <see cref="Page{T}"/> shape
    /// (<c>items</c> + <c>pageInfo</c>); the API returns every recipient in one page.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The envelope's recipients plus pagination metadata.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Page<Recipient>> ListAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<Page<Recipient>>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/recipients",
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Remove a recipient from an envelope.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="recipientId">The recipient id to remove.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <exception cref="NotFoundException">No such envelope or recipient (404).</exception>
    /// <exception cref="ConflictException">Recipients cannot be edited in the envelope's current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task RemoveAsync(
        string envelopeId,
        string recipientId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentException.ThrowIfNullOrEmpty(recipientId);
        return _transport.SendNoContentAsync(
            HttpVerb.Delete,
            $"/envelopes/{Uri.EscapeDataString(envelopeId)}/recipients/{Uri.EscapeDataString(recipientId)}",
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Send a reminder to a recipient who has not yet completed their signing action.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="recipientId">The recipient id to remind.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The reminder confirmation, including the running reminder count.</returns>
    /// <exception cref="NotFoundException">No such envelope or recipient (404).</exception>
    /// <exception cref="ConflictException">The recipient has already completed, or the envelope is not pending (409).</exception>
    /// <exception cref="ValidationException">The recipient cannot be reminded (e.g. no contact channel) (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<SendReminderResponse> SendReminderAsync(
        string envelopeId,
        string recipientId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentException.ThrowIfNullOrEmpty(recipientId);
        return _transport.SendAsync<SendReminderResponse>(
            HttpVerb.Post,
            $"/envelopes/{Uri.EscapeDataString(envelopeId)}/recipients/{Uri.EscapeDataString(recipientId)}/reminders",
            body: new { }, cancellationToken: cancellationToken);
    }
}
