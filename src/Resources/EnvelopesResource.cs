using SignSecure.Json;

namespace SignSecure.Resources;

/// <summary>
/// Operations for managing envelopes: create/upload, list, fetch, update, delete,
/// mint upload/download URLs, send for signing, track status, and cancel.
/// Access via <see cref="SignSecureClient.Envelopes"/>.
/// </summary>
public sealed class EnvelopesResource
{
    private const long MaxUploadBytes = 10L * 1024 * 1024;

    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.Envelopes"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public EnvelopesResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Create a new draft envelope. The response includes a presigned S3 POST
    /// (<see cref="CreateEnvelopeResponse.Upload"/>) that you must use to upload the
    /// PDF — or call <see cref="CreateAndUploadAsync"/> to do both in one step.
    /// </summary>
    /// <param name="request">The envelope to create (<c>FileName</c> is required).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created envelope plus its presigned upload configuration.</returns>
    /// <exception cref="ValidationException">The request body failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CreateEnvelopeResponse> CreateAsync(
        CreateEnvelopeRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<CreateEnvelopeResponse>(
            HttpVerb.Post, "/envelopes", body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Convenience helper: create a draft envelope and immediately upload the PDF to
    /// the returned presigned S3 POST (fields first, file last). Returns the original
    /// create response so you keep the envelope <c>Id</c>, <c>FileKey</c>, etc.
    /// </summary>
    /// <param name="file">The raw PDF bytes to upload.</param>
    /// <param name="request">
    /// The envelope to create. If <see cref="CreateEnvelopeRequest.FileName"/> is empty,
    /// supply one — it is sent to the API and used as the S3 file part name.
    /// </param>
    /// <param name="contentType">The uploaded file's content type (default <c>application/pdf</c>).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The create response (the envelope now has its PDF uploaded).</returns>
    /// <exception cref="ArgumentException"><paramref name="file"/> is empty or exceeds the 10&#160;MB limit.</exception>
    /// <exception cref="ValidationException">The create request failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">The envelope was created but the S3 upload failed; re-mint the URL with <see cref="GenerateUploadUrlAsync"/> and retry.</exception>
    /// <exception cref="TimeoutException">A request exceeded the configured timeout.</exception>
    public async Task<CreateEnvelopeResponse> CreateAndUploadAsync(
        byte[] file,
        CreateEnvelopeRequest request,
        string contentType = "application/pdf",
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(request);
        if (file.Length == 0)
        {
            throw new ArgumentException("The file to upload must not be empty.", nameof(file));
        }
        if (file.Length > MaxUploadBytes)
        {
            throw new ArgumentException(
                $"The file is {file.Length} bytes, which exceeds the 10 MB upload limit.", nameof(file));
        }

        var created = await CreateAsync(request, cancellationToken).ConfigureAwait(false);

        var fileName = string.IsNullOrEmpty(created.FileName) ? request.FileName : created.FileName;
        await _transport
            .UploadToPresignedPostAsync(created.Upload, file, fileName, contentType, cancellationToken)
            .ConfigureAwait(false);

        return created;
    }

    /// <summary>
    /// List envelopes, filtered and paginated. Returns a single <see cref="Page{T}"/>;
    /// use <see cref="ListAllAsync"/> to walk every page automatically.
    /// </summary>
    /// <param name="parameters">Optional filters and paging (page, limit, status, search).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>One page of envelope summaries plus pagination metadata.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="ValidationException">A query parameter was invalid (400/422).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Page<EnvelopeSummary>> ListAsync(
        EnvelopeListParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Page<EnvelopeSummary>>(
            HttpVerb.Get, "/envelopes",
            query: new KeyValuePair<string, string?>[]
            {
                new("page", parameters?.Page?.ToString()),
                new("limit", parameters?.Limit?.ToString()),
                new("status", parameters?.Status?.ToWireString()),
                new("search", parameters?.Search),
            },
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Auto-paginating variant of <see cref="ListAsync"/>: transparently walks every
    /// page and yields each envelope. Enumerate with <c>await foreach</c>.
    /// </summary>
    /// <param name="parameters">Optional filters; <c>Page</c> sets the starting page.</param>
    /// <returns>An async stream over all matching envelopes across all pages.</returns>
    /// <remarks>Each underlying page fetch may raise any exception documented on <see cref="ListAsync"/>.</remarks>
    public AutoPager<EnvelopeSummary> ListAllAsync(EnvelopeListParams? parameters = null)
    {
        var baseParams = parameters ?? new EnvelopeListParams();
        var start = baseParams.Page ?? 1;
        return new AutoPager<EnvelopeSummary>(
            (page, ct) => ListAsync(baseParams with { Page = page }, ct),
            start);
    }

    /// <summary>
    /// Fetch a single envelope by id.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The full envelope.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Envelope> GetAsync(string envelopeId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<Envelope>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Update a draft envelope's title.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="request">The update payload (new title, required).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The updated envelope's id, title, and update time.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ValidationException">The request body failed validation (400/422).</exception>
    /// <exception cref="ConflictException">The envelope is not in an updatable status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<UpdateEnvelopeResponse> UpdateAsync(
        string envelopeId,
        UpdateEnvelopeRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<UpdateEnvelopeResponse>(
            HttpVerb.Patch, $"/envelopes/{Uri.EscapeDataString(envelopeId)}",
            body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Delete an envelope permanently.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ConflictException">The envelope cannot be deleted in its current status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task DeleteAsync(string envelopeId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendNoContentAsync(
            HttpVerb.Delete, $"/envelopes/{Uri.EscapeDataString(envelopeId)}", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Mint a fresh presigned S3 POST for (re-)uploading a draft envelope's PDF —
    /// e.g. after the original upload URL expired.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>A new presigned upload configuration.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ConflictException">The envelope is not in a state that accepts a new upload (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<GenerateUploadUrlResponse> GenerateUploadUrlAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<GenerateUploadUrlResponse>(
            HttpVerb.Post, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/uploads",
            body: new { }, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Get a short-lived presigned URL to download an envelope's PDF file.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The download URL, its expiry, and the file name.</returns>
    /// <exception cref="NotFoundException">No envelope or file with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<DownloadUrlResponse> GetDownloadUrlAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<DownloadUrlResponse>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/file", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Send an envelope for signing, transitioning it out of <c>draft</c> and
    /// notifying recipients. Workflow settings are configured at envelope creation.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The send result, including per-recipient action URLs.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ValidationException">The envelope is not ready to send — e.g. no file, recipients, or fields (400/422).</exception>
    /// <exception cref="ConflictException">The envelope has already been sent or is in a terminal status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<SendEnvelopeResponse> SendAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<SendEnvelopeResponse>(
            HttpVerb.Post, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/send",
            body: new { }, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Get the live signing progress of an envelope (status, completed count,
    /// percentage, and per-recipient state).
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The signing progress snapshot.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<SigningProgress> GetStatusAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<SigningProgress>(
            HttpVerb.Get, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/status", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Cancel an in-progress signing workflow. All pending recipient actions are
    /// voided and the envelope moves to <c>rejected</c>.
    /// </summary>
    /// <param name="envelopeId">The envelope id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The cancellation confirmation and final status.</returns>
    /// <exception cref="NotFoundException">No envelope with that id exists (404).</exception>
    /// <exception cref="ConflictException">The envelope is not in a cancellable status (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CancelSigningResponse> CancelAsync(
        string envelopeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(envelopeId);
        return _transport.SendAsync<CancelSigningResponse>(
            HttpVerb.Post, $"/envelopes/{Uri.EscapeDataString(envelopeId)}/cancel",
            body: new { }, cancellationToken: cancellationToken);
    }
}
