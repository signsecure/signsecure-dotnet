using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Workflow settings for an envelope or template.
/// </summary>
public sealed record WorkflowConfig
{
    /// <summary>Whether recipients act sequentially or in parallel.</summary>
    [JsonPropertyName("mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkflowMode? Mode { get; init; }

    /// <summary>How recipients are verified before signing.</summary>
    [JsonPropertyName("verificationMethod")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VerificationMethod? VerificationMethod { get; init; }

    /// <summary>An optional message shown to recipients.</summary>
    [JsonPropertyName("message")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; init; }

    /// <summary>
    /// Optional URL to redirect signers/approvers back to after completing. The API
    /// appends <c>envelopeId</c>, <c>signerEmail</c>, <c>role</c>, <c>status</c>,
    /// and <c>event</c> query parameters.
    /// </summary>
    [JsonPropertyName("redirectUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RedirectUrl { get; init; }

    /// <summary>Email notification preference (defaults to <c>all</c> if omitted).</summary>
    [JsonPropertyName("emailNotifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EmailNotificationPreference? EmailNotifications { get; init; }

    /// <summary>WhatsApp notification preference (defaults to <c>none</c> if omitted).</summary>
    [JsonPropertyName("whatsappNotifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WhatsappNotificationPreference? WhatsappNotifications { get; init; }
}

/// <summary>
/// Request body for creating an envelope.
/// </summary>
public sealed record CreateEnvelopeRequest
{
    /// <summary>Name for the PDF file, e.g. <c>contract.pdf</c> (required).</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>Envelope title. Defaults to <see cref="FileName"/> if not provided.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Recipients to add at creation time.</summary>
    [JsonPropertyName("recipients")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<RecipientInput>? Recipients { get; init; }

    /// <summary>Workflow settings for the envelope.</summary>
    [JsonPropertyName("workflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkflowConfig? Workflow { get; init; }
}

/// <summary>
/// Response from creating an envelope. Contains the presigned <see cref="Upload"/>
/// used to POST the PDF directly to S3.
/// </summary>
public sealed record CreateEnvelopeResponse
{
    /// <summary>The new envelope's id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The envelope title.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;

    /// <summary>The PDF file name.</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;

    /// <summary>The envelope status (e.g. <c>draft</c>).</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;

    /// <summary>The storage key for the file.</summary>
    [JsonPropertyName("fileKey")] public string FileKey { get; init; } = string.Empty;

    /// <summary>The presigned S3 POST upload configuration for the PDF.</summary>
    [JsonPropertyName("upload")] public PresignedPostUpload Upload { get; init; } = new();

    /// <summary>How long the upload URL is valid, in seconds.</summary>
    [JsonPropertyName("expiresIn")] public int ExpiresIn { get; init; }

    /// <summary>The maximum accepted file size, in bytes (e.g. 10485760 = 10&#160;MB).</summary>
    [JsonPropertyName("maxFileSize")] public int MaxFileSize { get; init; }

    /// <summary>When the envelope was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>The number of recipients added at creation.</summary>
    [JsonPropertyName("recipientsAdded")] public int RecipientsAdded { get; init; }
}

/// <summary>
/// A full envelope as returned by <c>envelopes.Get</c>.
/// </summary>
public sealed record Envelope
{
    /// <summary>The envelope id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The envelope title.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;

    /// <summary>The envelope status.</summary>
    [JsonPropertyName("status")] public EnvelopeStatus Status { get; init; }

    /// <summary>The storage key for the file.</summary>
    [JsonPropertyName("fileKey")] public string FileKey { get; init; } = string.Empty;

    /// <summary>When the envelope was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the envelope was last updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// A condensed envelope as returned in list results.
/// </summary>
public sealed record EnvelopeSummary
{
    /// <summary>The envelope id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The envelope title.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;

    /// <summary>The envelope status.</summary>
    [JsonPropertyName("status")] public EnvelopeStatus Status { get; init; }

    /// <summary>When the envelope was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the envelope was last updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>The total number of recipients.</summary>
    [JsonPropertyName("totalRecipients")] public int TotalRecipients { get; init; }

    /// <summary>The number of completed recipient actions.</summary>
    [JsonPropertyName("completedActions")] public int CompletedActions { get; init; }
}

/// <summary>
/// Response from updating an envelope's title.
/// </summary>
public sealed record UpdateEnvelopeResponse
{
    /// <summary>The envelope id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The updated title.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;

    /// <summary>When the envelope was updated.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// Request body for updating an envelope's title.
/// </summary>
public sealed record UpdateEnvelopeRequest
{
    /// <summary>The new title (required).</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;
}

/// <summary>
/// Response from generating a fresh presigned upload URL for a draft envelope.
/// </summary>
public sealed record GenerateUploadUrlResponse
{
    /// <summary>The presigned S3 POST upload configuration.</summary>
    [JsonPropertyName("upload")] public PresignedPostUpload Upload { get; init; } = new();

    /// <summary>The storage key for the file.</summary>
    [JsonPropertyName("fileKey")] public string FileKey { get; init; } = string.Empty;

    /// <summary>How long the upload URL is valid, in seconds.</summary>
    [JsonPropertyName("expiresIn")] public int ExpiresIn { get; init; }

    /// <summary>The maximum accepted file size, in bytes.</summary>
    [JsonPropertyName("maxFileSize")] public int MaxFileSize { get; init; }
}

/// <summary>
/// Response from requesting a download URL for an envelope's file.
/// </summary>
public sealed record DownloadUrlResponse
{
    /// <summary>The presigned download URL.</summary>
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;

    /// <summary>How long the download URL is valid, in seconds.</summary>
    [JsonPropertyName("expiresIn")] public int ExpiresIn { get; init; }

    /// <summary>The file name.</summary>
    [JsonPropertyName("fileName")] public string FileName { get; init; } = string.Empty;
}

/// <summary>
/// Request body for sending an envelope. Currently empty; all workflow settings
/// are configured at envelope creation.
/// </summary>
public sealed record SendEnvelopeRequest;

/// <summary>
/// A recipient entry within a <see cref="SendEnvelopeResponse"/>.
/// </summary>
public sealed record SentRecipient
{
    /// <summary>The recipient id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The recipient's display name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The recipient's email.</summary>
    [JsonPropertyName("email")] public string Email { get; init; } = string.Empty;

    /// <summary>The recipient's role.</summary>
    [JsonPropertyName("role")] public string Role { get; init; } = string.Empty;

    /// <summary>The recipient's signing order.</summary>
    [JsonPropertyName("order")] public int Order { get; init; }

    /// <summary>The recipient's status.</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;

    /// <summary>The direct signing/action URL for this recipient.</summary>
    [JsonPropertyName("actionUrl")] public string? ActionUrl { get; init; }
}

/// <summary>
/// The resolved workflow within a <see cref="SendEnvelopeResponse"/>.
/// </summary>
public sealed record SentWorkflow
{
    /// <summary>The workflow mode.</summary>
    [JsonPropertyName("mode")] public string? Mode { get; init; }

    /// <summary>The verification method.</summary>
    [JsonPropertyName("verificationMethod")] public string? VerificationMethod { get; init; }

    /// <summary>The workflow message.</summary>
    [JsonPropertyName("message")] public string? Message { get; init; }

    /// <summary>How often reminders are sent, in hours.</summary>
    [JsonPropertyName("reminderEveryHours")] public double? ReminderEveryHours { get; init; }

    /// <summary>When the workflow expires.</summary>
    [JsonPropertyName("expiresAt")] public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>The resolved email notification preference.</summary>
    [JsonPropertyName("emailNotifications")] public EmailNotificationPreference? EmailNotifications { get; init; }

    /// <summary>The resolved WhatsApp notification preference.</summary>
    [JsonPropertyName("whatsappNotifications")] public WhatsappNotificationPreference? WhatsappNotifications { get; init; }
}

/// <summary>
/// Response from sending an envelope for signing.
/// </summary>
public sealed record SendEnvelopeResponse
{
    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The envelope id.</summary>
    [JsonPropertyName("envelopeId")] public string EnvelopeId { get; init; } = string.Empty;

    /// <summary>The envelope status after sending (e.g. <c>pending</c>).</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;

    /// <summary>The recipients the envelope was sent to.</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<SentRecipient> Recipients { get; init; } = Array.Empty<SentRecipient>();

    /// <summary>The resolved workflow.</summary>
    [JsonPropertyName("workflow")] public SentWorkflow? Workflow { get; init; }
}

/// <summary>
/// A recipient's progress within a <see cref="SigningProgress"/>.
/// </summary>
public sealed record SigningProgressRecipient
{
    /// <summary>The recipient's display name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>The recipient's email.</summary>
    [JsonPropertyName("email")] public string Email { get; init; } = string.Empty;

    /// <summary>The recipient's status.</summary>
    [JsonPropertyName("status")] public RecipientStatus Status { get; init; }

    /// <summary>When the recipient signed, if applicable.</summary>
    [JsonPropertyName("signedAt")] public DateTimeOffset? SignedAt { get; init; }

    /// <summary>The recipient's signing order.</summary>
    [JsonPropertyName("order")] public int Order { get; init; }
}

/// <summary>
/// Signing progress for an envelope.
/// </summary>
public sealed record SigningProgress
{
    /// <summary>The envelope id.</summary>
    [JsonPropertyName("envelopeId")] public string EnvelopeId { get; init; } = string.Empty;

    /// <summary>The envelope status.</summary>
    [JsonPropertyName("status")] public EnvelopeStatus Status { get; init; }

    /// <summary>The total number of recipients.</summary>
    [JsonPropertyName("totalRecipients")] public int TotalRecipients { get; init; }

    /// <summary>The number of recipients that have completed their action.</summary>
    [JsonPropertyName("completedCount")] public int CompletedCount { get; init; }

    /// <summary>The completion percentage (0–100).</summary>
    [JsonPropertyName("percentage")] public double Percentage { get; init; }

    /// <summary>Per-recipient progress.</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<SigningProgressRecipient> Recipients { get; init; } = Array.Empty<SigningProgressRecipient>();
}

/// <summary>
/// Response from cancelling an envelope's signing workflow.
/// </summary>
public sealed record CancelSigningResponse
{
    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The envelope id.</summary>
    [JsonPropertyName("envelopeId")] public string EnvelopeId { get; init; } = string.Empty;

    /// <summary>The envelope status after cancellation (<c>rejected</c>).</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;
}
