namespace SignSecure.Resources;

/// <summary>
/// Operations for managing an envelope's interactive form fields: save, list,
/// delete (one or all), and read filled values. Access via
/// <see cref="SignSecureClient.FormFields"/>.
/// </summary>
public sealed class FormFieldsResource
{
    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.FormFields"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public FormFieldsResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Save form fields on an envelope. By default this replaces all existing fields;
    /// set <see cref="SaveFieldsRequest.ReplaceExisting"/> to <c>false</c> to append.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="request">The fields to save.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The saved fields and the envelope's total field count.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ValidationException">A field failed validation (400/422).</exception>
    /// <exception cref="ConflictException">Fields cannot be edited in the envelope's current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<SaveFieldsResponse> SaveAsync(
        string envelopeId,
        SaveFieldsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<SaveFieldsResponse>(
            HttpVerb.Post, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/fields",
            body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// List every form field on an envelope. Returns an <see cref="ItemsResult{T}"/>
    /// (<c>items</c> + a flat <c>total</c>), not a paginated <see cref="Page{T}"/>.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>All fields on the envelope plus a total count.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<ItemsResult<FormField>> ListAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<ItemsResult<FormField>>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/fields",
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Delete all form fields from an envelope.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ConflictException">Fields cannot be edited in the envelope's current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task DeleteAllAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendNoContentAsync(
            HttpVerb.Delete, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/fields",
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Delete a single form field from an envelope.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="fieldId">The form field id to delete.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <exception cref="NotFoundException">No such envelope or field (404).</exception>
    /// <exception cref="ConflictException">Fields cannot be edited in the envelope's current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task DeleteAsync(
        string envelopeId,
        string fieldId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentException.ThrowIfNullOrEmpty(fieldId);
        return _transport.SendNoContentAsync(
            HttpVerb.Delete,
            $"/envelopes/{Uri.EscapeDataString(envelopeId)}/fields/{Uri.EscapeDataString(fieldId)}",
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Read the values recipients have filled into an envelope's form fields. Returns
    /// an <see cref="ItemsResult{T}"/> (<c>items</c> + a flat <c>total</c>).
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The filled values plus a total count.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<ItemsResult<FilledValue>> GetValuesAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<ItemsResult<FilledValue>>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/fields/values",
            cancellationToken: cancellationToken);
    }
}
