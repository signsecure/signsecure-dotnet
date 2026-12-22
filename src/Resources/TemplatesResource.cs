using SignSecure.Json;

namespace SignSecure.Resources;

/// <summary>
/// Operations for managing reusable templates: create/upload, list, fetch, update,
/// delete, create an envelope from a template, and duplicate. Access via
/// <see cref="SignSecureClient.Templates"/>.
/// </summary>
public sealed class TemplatesResource
{
    private const long MaxUploadBytes = 10L * 1024 * 1024;

    private readonly SignSecureTransport _transport;

    /// <summary>Create the resource over a shared transport. Prefer <see cref="SignSecureClient.Templates"/>.</summary>
    /// <param name="transport">The shared HTTP transport.</param>
    public TemplatesResource(SignSecureTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    /// <summary>
    /// Create a new template. The response includes a presigned S3 POST
    /// (<see cref="CreateTemplateResponse.Upload"/>) to upload the PDF — or call
    /// <see cref="CreateAndUploadAsync"/> to do both in one step.
    /// </summary>
    /// <param name="request">The template to create (<c>Name</c> and <c>FileName</c> are required).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created template plus its presigned upload configuration.</returns>
    /// <exception cref="ValidationException">The request body failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CreateTemplateResponse> CreateAsync(
        CreateTemplateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<CreateTemplateResponse>(
            HttpVerb.Post, "/templates", body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Convenience helper: create a template and immediately upload the PDF to the
    /// returned presigned S3 POST (fields first, file last). Returns the original
    /// create response so you keep the template <c>Id</c>, <c>FileKey</c>, etc.
    /// </summary>
    /// <param name="file">The raw PDF bytes to upload.</param>
    /// <param name="request">
    /// The template to create. If <see cref="CreateTemplateRequest.FileName"/> is empty,
    /// supply one — it is sent to the API and used as the S3 file part name.
    /// </param>
    /// <param name="contentType">The uploaded file's content type (default <c>application/pdf</c>).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The create response (the template now has its PDF uploaded).</returns>
    /// <exception cref="ArgumentException"><paramref name="file"/> is empty or exceeds the 10&#160;MB limit.</exception>
    /// <exception cref="ValidationException">The create request failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">The template was created but the S3 upload failed; re-create or retry.</exception>
    /// <exception cref="TimeoutException">A request exceeded the configured timeout.</exception>
    public async Task<CreateTemplateResponse> CreateAndUploadAsync(
        byte[] file,
        CreateTemplateRequest request,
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
    /// List templates, filtered, sorted, and paginated. Returns a single
    /// <see cref="Page{T}"/>; use <see cref="ListAllAsync"/> to walk every page.
    /// </summary>
    /// <param name="parameters">Optional filters, sorting, and paging.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>One page of template summaries plus pagination metadata.</returns>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="ValidationException">A query parameter was invalid (400/422).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Page<TemplateSummary>> ListAsync(
        TemplateListParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Page<TemplateSummary>>(
            HttpVerb.Get, "/templates",
            query: new KeyValuePair<string, string?>[]
            {
                new("page", parameters?.Page?.ToString()),
                new("limit", parameters?.Limit?.ToString()),
                new("status", parameters?.Status?.ToWireString()),
                new("search", parameters?.Search),
                new("sortBy", SortByWire(parameters?.SortBy)),
                new("sortOrder", SortOrderWire(parameters?.SortOrder)),
            },
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Auto-paginating variant of <see cref="ListAsync"/>: transparently walks every
    /// page and yields each template. Enumerate with <c>await foreach</c>.
    /// </summary>
    /// <param name="parameters">Optional filters/sorting; <c>Page</c> sets the starting page.</param>
    /// <returns>An async stream over all matching templates across all pages.</returns>
    /// <remarks>Each underlying page fetch may raise any exception documented on <see cref="ListAsync"/>.</remarks>
    public AutoPager<TemplateSummary> ListAllAsync(TemplateListParams? parameters = null)
    {
        var baseParams = parameters ?? new TemplateListParams();
        var start = baseParams.Page ?? 1;
        return new AutoPager<TemplateSummary>(
            (page, ct) => ListAsync(baseParams with { Page = page }, ct),
            start);
    }

    /// <summary>
    /// Fetch a single template by id.
    /// </summary>
    /// <param name="templateId">The template id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The full template, including its recipients and workflow.</returns>
    /// <exception cref="NotFoundException">No template with that id exists (404).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<Template> GetAsync(string templateId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        return _transport.SendAsync<Template>(
            HttpVerb.Get, $"/templates/{Uri.EscapeDataString(templateId)}", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Update a template's name, description, and/or workflow.
    /// </summary>
    /// <param name="templateId">The template id.</param>
    /// <param name="request">The fields to change (all optional).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The updated template summary.</returns>
    /// <exception cref="NotFoundException">No template with that id exists (404).</exception>
    /// <exception cref="ValidationException">The request body failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<UpdateTemplateResponse> UpdateAsync(
        string templateId,
        UpdateTemplateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<UpdateTemplateResponse>(
            HttpVerb.Patch, $"/templates/{Uri.EscapeDataString(templateId)}",
            body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Delete a template permanently.
    /// </summary>
    /// <param name="templateId">The template id.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <exception cref="NotFoundException">No template with that id exists (404).</exception>
    /// <exception cref="ConflictException">The template cannot be deleted (e.g. still in use) (409).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task DeleteAsync(string templateId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        return _transport.SendNoContentAsync(
            HttpVerb.Delete, $"/templates/{Uri.EscapeDataString(templateId)}", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Create a new envelope from a template, mapping the template's recipient
    /// placeholders to real people.
    /// </summary>
    /// <param name="templateId">The template id.</param>
    /// <param name="request">The envelope title and recipient mappings.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The new envelope's id and status.</returns>
    /// <exception cref="NotFoundException">No template with that id exists (404).</exception>
    /// <exception cref="ValidationException">The request body or a mapping failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<CreateEnvelopeFromTemplateResponse> CreateEnvelopeAsync(
        string templateId,
        CreateEnvelopeFromTemplateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync<CreateEnvelopeFromTemplateResponse>(
            HttpVerb.Post, $"/templates/{Uri.EscapeDataString(templateId)}/documents",
            body: request, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Duplicate a template into a new copy.
    /// </summary>
    /// <param name="templateId">The template id to copy.</param>
    /// <param name="request">Optional copy settings (e.g. a new name). May be <c>null</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The new copy's id, name, and creation time.</returns>
    /// <exception cref="NotFoundException">No template with that id exists (404).</exception>
    /// <exception cref="ValidationException">The request body failed validation (400/422).</exception>
    /// <exception cref="AuthenticationException">The API key is missing or invalid (401).</exception>
    /// <exception cref="PermissionException">The key lacks permission (403).</exception>
    /// <exception cref="RateLimitException">The rate/usage limit was exceeded (429 or 403 usage-limit).</exception>
    /// <exception cref="ServerException">The server returned a 5xx error.</exception>
    /// <exception cref="NetworkException">A transport-level failure occurred.</exception>
    /// <exception cref="TimeoutException">The request exceeded the configured timeout.</exception>
    public Task<DuplicateTemplateResponse> DuplicateAsync(
        string templateId,
        DuplicateTemplateRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        return _transport.SendAsync<DuplicateTemplateResponse>(
            HttpVerb.Post, $"/templates/{Uri.EscapeDataString(templateId)}/copies",
            body: request ?? new DuplicateTemplateRequest(), cancellationToken: cancellationToken);
    }

    private static string? SortByWire(TemplateSortBy? sortBy) => sortBy switch
    {
        TemplateSortBy.Name => "name",
        TemplateSortBy.CreatedAt => "createdAt",
        TemplateSortBy.UsageCount => "usageCount",
        _ => null,
    };

    private static string? SortOrderWire(SortOrder? order) => order switch
    {
        SortOrder.Ascending => "asc",
        SortOrder.Descending => "desc",
        _ => null,
    };
}
