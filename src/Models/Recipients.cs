using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// A recipient to add to an envelope or template. A recipient needs a
/// <see cref="Name"/> plus at least one way to reach them — an <see cref="Email"/>,
/// a <see cref="Phone"/>, or both.
/// </summary>
public sealed record RecipientInput
{
    /// <summary>The recipient's display name (required).</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>Recipient email. Optional when a phone is provided.</summary>
    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    /// <summary>Recipient phone in E.164 format (e.g. <c>+14155552671</c>), used for WhatsApp delivery.</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Phone { get; init; }

    /// <summary>Signing order for sequential workflows.</summary>
    [JsonPropertyName("order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Order { get; init; }

    /// <summary>The recipient's role.</summary>
    [JsonPropertyName("role")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RecipientRole? Role { get; init; }

    /// <summary>The signature method this recipient must use.</summary>
    [JsonPropertyName("signatureMethod")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SignatureMethod? SignatureMethod { get; init; }

    /// <summary>
    /// The methods the signer can choose from, each listed once. Use it with
    /// <see cref="SignSecure.SignatureMethod.All"/>.
    /// </summary>
    [JsonPropertyName("signatureMethods")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SignatureMethod>? SignatureMethods { get; init; }

    /// <summary>How this recipient is verified before signing.</summary>
    [JsonPropertyName("verificationMethod")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VerificationMethod? VerificationMethod { get; init; }

    /// <summary>Where this recipient's signature is placed on the PDF.</summary>
    [JsonPropertyName("signaturePlacement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SignaturePlacement? SignaturePlacement { get; init; }

    /// <summary>
    /// Optional recipient identifier. Only meaningful in template context, where
    /// it acts as a placeholder id that later maps to a real recipient.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
}

/// <summary>
/// A recipient as returned by the API.
/// </summary>
public sealed record Recipient
{
    /// <summary>The recipient's unique id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The recipient's display name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>Recipient email. Empty string for phone-only recipients.</summary>
    [JsonPropertyName("email")] public string Email { get; init; } = string.Empty;

    /// <summary>Recipient phone in E.164 format, or <c>null</c> when no phone is set.</summary>
    [JsonPropertyName("phone")] public string? Phone { get; init; }

    /// <summary>The recipient's role.</summary>
    [JsonPropertyName("role")] public RecipientRole Role { get; init; }

    /// <summary>The recipient's signing order.</summary>
    [JsonPropertyName("order")] public int Order { get; init; }

    /// <summary>The recipient's current status.</summary>
    [JsonPropertyName("status")] public RecipientStatus Status { get; init; }

    /// <summary>The signature method assigned to the recipient.</summary>
    [JsonPropertyName("signatureMethod")] public SignatureMethod SignatureMethod { get; init; }

    /// <summary>The methods the recipient can choose from, or <c>null</c> when not limited.</summary>
    [JsonPropertyName("signatureMethods")] public IReadOnlyList<SignatureMethod>? SignatureMethods { get; init; }
}

/// <summary>
/// Request body for adding recipients to an envelope.
/// </summary>
public sealed record AddRecipientsRequest
{
    /// <summary>The recipients to add (required).</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<RecipientInput> Recipients { get; init; } = Array.Empty<RecipientInput>();

    /// <summary>
    /// Whether to replace existing recipients rather than append. Defaults to
    /// <c>false</c> (append).
    /// </summary>
    [JsonPropertyName("replaceExisting")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReplaceExisting { get; init; }
}

/// <summary>
/// Response from adding recipients to an envelope.
/// </summary>
public sealed record AddRecipientsResponse
{
    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The recipients that were added.</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<Recipient> Recipients { get; init; } = Array.Empty<Recipient>();
}

/// <summary>Queue status for a single reminder channel.</summary>
public sealed record ReminderDelivery(
    [property: JsonPropertyName("channel")] string Channel,
    [property: JsonPropertyName("status")] string Status);

/// <summary>
/// Response from sending a reminder to a recipient.
/// </summary>
public sealed record SendReminderResponse
{
    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The id of the reminded recipient.</summary>
    [JsonPropertyName("recipientId")] public string RecipientId { get; init; } = string.Empty;

    /// <summary>The email of the reminded recipient.</summary>
    [JsonPropertyName("recipientEmail")] public string RecipientEmail { get; init; } = string.Empty;

    /// <summary>The phone number of the reminded recipient, if any.</summary>
    [JsonPropertyName("recipientPhone")] public string? RecipientPhone { get; init; }

    /// <summary>Outcomes for the email and WhatsApp channels used.</summary>
    [JsonPropertyName("deliveries")] public IReadOnlyList<ReminderDelivery> Deliveries { get; init; } = [];

    /// <summary>Earliest time another reminder can be sent.</summary>
    [JsonPropertyName("resendAvailableAt")] public DateTimeOffset? ResendAvailableAt { get; init; }

    /// <summary>The cumulative number of email reminders queued for this recipient.</summary>
    [JsonPropertyName("remindersSent")] public int RemindersSent { get; init; }
}
