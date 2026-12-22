using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Request body for creating a template.
/// </summary>
public sealed record CreateTemplateRequest
{
    /// <summary>The template name (required).</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>Name for the PDF file, e.g. <c>nda-template.pdf</c> (required).</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>An optional description.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Template recipients.</summary>
    [JsonPropertyName("recipients")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<RecipientInput>? Recipients { get; init; }

    /// <summary>Workflow settings.</summary>
    [JsonPropertyName("workflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkflowConfig? Workflow { get; init; }

    /// <summary>Template fields in API format, including id, fieldKey and assignee.</summary>
    [JsonPropertyName("formFields")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IReadOnlyDictionary<string, object?>>? FormFields { get; init; }
}

/// <summary>
/// Response from creating a template. Contains the presigned <see cref="Upload"/>
/// used to POST the PDF directly to S3.
/// </summary>
public sealed record CreateTemplateResponse
{
    /// <summary>The new template's id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The template name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The PDF file name.</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>The storage key for the file.</summary>
    [JsonPropertyName("fileKey")] public string FileKey { get; init; } = string.Empty;

    /// <summary>The presigned S3 POST upload configuration for the PDF.</summary>
    [JsonPropertyName("upload")] public PresignedPostUpload Upload { get; init; } = new();

    /// <summary>How long the upload URL is valid, in seconds.</summary>
    [JsonPropertyName("expiresIn")] public int ExpiresIn { get; init; }

    /// <summary>The maximum accepted file size, in bytes.</summary>
    [JsonPropertyName("maxFileSize")] public int MaxFileSize { get; init; }

    /// <summary>When the template was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>The number of recipients on the template.</summary>
    [JsonPropertyName("recipientsCount")] public int RecipientsCount { get; init; }
}

/// <summary>
/// A full template as returned by <c>templates.Get</c>.
/// </summary>
public sealed record Template
{
    /// <summary>Template fields, including the sender or recipient assignment.</summary>
    [JsonPropertyName("formFields")]
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> FormFields { get; init; } = [];

    /// <summary>The template id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The template name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The template description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }

    /// <summary>The PDF file name.</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>The file size in bytes.</summary>
    [JsonPropertyName("fileSize")] public int FileSize { get; init; }

    /// <summary>The template status.</summary>
    [JsonPropertyName("status")] public TemplateStatus Status { get; init; }

    /// <summary>The template's recipients.</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<Recipient> Recipients { get; init; } = Array.Empty<Recipient>();

    /// <summary>The template's workflow settings.</summary>
    [JsonPropertyName("workflow")] public WorkflowConfig? Workflow { get; init; }

    /// <summary>How many times the template has been used.</summary>
    [JsonPropertyName("usageCount")] public int UsageCount { get; init; }

    /// <summary>When the template was last used.</summary>
    [JsonPropertyName("lastUsedAt")] public DateTimeOffset? LastUsedAt { get; init; }

    /// <summary>When the template was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the template was last updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// A condensed template as returned in list results.
/// </summary>
public sealed record TemplateSummary
{
    /// <summary>The template id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The template name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The template description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }

    /// <summary>The PDF file name.</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>The template status.</summary>
    [JsonPropertyName("status")] public TemplateStatus Status { get; init; }

    /// <summary>How many times the template has been used.</summary>
    [JsonPropertyName("usageCount")] public int UsageCount { get; init; }

    /// <summary>The number of recipients on the template.</summary>
    [JsonPropertyName("recipientsCount")] public int RecipientsCount { get; init; }

    /// <summary>When the template was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the template was last updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Request body for updating a template.
/// </summary>
public sealed record UpdateTemplateRequest
{
    /// <summary>Replacement template fields. Pass an empty list to clear them.</summary>
    [JsonPropertyName("formFields")]
    public IReadOnlyList<IReadOnlyDictionary<string, object?>>? FormFields { get; init; }

    /// <summary>Replacement template recipient placeholders.</summary>
    [JsonPropertyName("recipients")] public IReadOnlyList<RecipientInput>? Recipients { get; init; }

    /// <summary>Archive or restore this template.</summary>
    [JsonPropertyName("status")] public TemplateStatus? Status { get; init; }

    /// <summary>The new name.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>The new description.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>The new workflow settings.</summary>
    [JsonPropertyName("workflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkflowConfig? Workflow { get; init; }
}

/// <summary>
/// Response from updating a template.
/// </summary>
public sealed record UpdateTemplateResponse
{
    /// <summary>Template status after the update.</summary>
    [JsonPropertyName("status")] public TemplateStatus Status { get; init; }

    /// <summary>Number of fields on the updated template.</summary>
    [JsonPropertyName("formFieldsCount")] public int FormFieldsCount { get; init; }

    /// <summary>The template id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The template name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The template description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }

    /// <summary>The number of recipients on the template.</summary>
    [JsonPropertyName("recipientsCount")] public int RecipientsCount { get; init; }

    /// <summary>When the template was updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Maps a template recipient placeholder to a real person when creating an
/// envelope from a template.
/// </summary>
public sealed record TemplateRecipientMapping
{
    /// <summary>The placeholder recipient id from the template (required).</summary>
    [JsonPropertyName("templateRecipientId")]
    public string TemplateRecipientId { get; init; } = string.Empty;

    /// <summary>The real recipient's name (required).</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The real recipient's email. Optional when a phone is provided.</summary>
    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    /// <summary>The real recipient's E.164 phone. Optional when an email is provided.</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Phone { get; init; }
}

/// <summary>A sender-prefill value. Value may be a string, boolean, number, or string list.</summary>
public sealed record TemplatePrefillValue(
    [property: JsonPropertyName("fieldId")] string FieldId,
    [property: JsonPropertyName("fieldKey")] string FieldKey,
    [property: JsonPropertyName("value")] object Value);

/// <summary>
/// Request body for creating an envelope from a template.
/// </summary>
public sealed record CreateEnvelopeFromTemplateRequest
{
    /// <summary>The envelope title (required).</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;

    /// <summary>The recipient mappings (required).</summary>
    [JsonPropertyName("recipientMapping")]
    public IReadOnlyList<TemplateRecipientMapping> RecipientMapping { get; init; }
        = Array.Empty<TemplateRecipientMapping>();

    /// <summary>Values for sender-owned fields on the template.</summary>
    [JsonPropertyName("prefillValues")]
    public IReadOnlyList<TemplatePrefillValue>? PrefillValues { get; init; }

    /// <summary>Optional workflow overrides.</summary>
    [JsonPropertyName("workflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkflowConfig? Workflow { get; init; }
}

/// <summary>
/// Response from creating an envelope from a template.
/// </summary>
public sealed record CreateEnvelopeFromTemplateResponse
{
    /// <summary>The new envelope's id.</summary>
    [JsonPropertyName("envelopeId")] public string EnvelopeId { get; init; } = string.Empty;

    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The envelope status (e.g. <c>draft</c>).</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;
}

/// <summary>
/// Request body for duplicating a template.
/// </summary>
public sealed record DuplicateTemplateRequest
{
    /// <summary>The name for the copy. If omitted, the API derives one.</summary>
    [JsonPropertyName("newName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NewName { get; init; }
}

/// <summary>
/// Response from duplicating a template.
/// </summary>
public sealed record DuplicateTemplateResponse
{
    /// <summary>The new template copy's id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The copy's name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>When the copy was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }
}
