using System.Text.Json.Serialization;
using SignSecure.Json;

namespace SignSecure;

/// <summary>
/// Lifecycle status of an envelope.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<EnvelopeStatus>))]
public enum EnvelopeStatus
{
    /// <summary>An unrecognized status returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Being prepared; recipients/fields can still be edited.</summary>
    [EnumMemberValue("draft")] Draft,

    /// <summary>An e-stamp is being prepared before signing.</summary>
    [EnumMemberValue("estamping")] Estamping,

    /// <summary>Sent and awaiting recipient action.</summary>
    [EnumMemberValue("pending")] Pending,

    /// <summary>All actions completed successfully.</summary>
    [EnumMemberValue("completed")] Completed,

    /// <summary>Signing was rejected or cancelled.</summary>
    [EnumMemberValue("rejected")] Rejected,

    /// <summary>The signing deadline has passed.</summary>
    [EnumMemberValue("expired")] Expired,

    /// <summary>Processing failed.</summary>
    [EnumMemberValue("failed")] Failed,
}

/// <summary>
/// The role a recipient plays in the signing workflow.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<RecipientRole>))]
public enum RecipientRole
{
    /// <summary>An unrecognized role returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Must sign the document.</summary>
    [EnumMemberValue("signer")] Signer,

    /// <summary>Must approve (but does not sign).</summary>
    [EnumMemberValue("approver")] Approver,

    /// <summary>Receives a copy only; takes no action.</summary>
    [EnumMemberValue("cc")] Cc,
}

/// <summary>
/// The signature method a recipient must use.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<SignatureMethod>))]
public enum SignatureMethod
{
    /// <summary>An unrecognized method returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Electronic signature (supports text or coordinate placement).</summary>
    [EnumMemberValue("electronic")] Electronic,

    /// <summary>Digital Signature Certificate on a USB token (coordinate placement only).</summary>
    [EnumMemberValue("dsc_usb")] DscUsb,

    /// <summary>Aadhaar OTP eSign (supports text or coordinate placement).</summary>
    [EnumMemberValue("aadhaar_otp")] AadhaarOtp,

    /// <summary>
    /// Let the signer choose the method at signing time. Use
    /// <see cref="RecipientInput.SignatureMethods"/> to limit the choice.
    /// </summary>
    [EnumMemberValue("all")] All,

    /// <summary>Aadhaar eSign with a fingerprint or iris device (supports text or coordinate placement).</summary>
    [EnumMemberValue("aadhaar_biometric")] AadhaarBiometric,
}

/// <summary>
/// How a recipient's identity is verified before signing.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<VerificationMethod>))]
public enum VerificationMethod
{
    /// <summary>An unrecognized method returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Access via the signing link only; no additional verification.</summary>
    [EnumMemberValue("link_only")] LinkOnly,

    /// <summary>Verify the recipient's email before signing.</summary>
    [EnumMemberValue("email_verification")] EmailVerification,
    /// <summary>Verify the recipient using WhatsApp.</summary>
    [EnumMemberValue("whatsapp_verification")] WhatsappVerification,
    /// <summary>Let the recipient choose between email and WhatsApp verification.</summary>
    [EnumMemberValue("email_or_whatsapp_verification")] EmailOrWhatsappVerification,
}

/// <summary>
/// Whether recipients act sequentially or in parallel.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<WorkflowMode>))]
public enum WorkflowMode
{
    /// <summary>An unrecognized mode returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Recipients act one after another, in order.</summary>
    [EnumMemberValue("sequential")] Sequential,

    /// <summary>All recipients act at the same time.</summary>
    [EnumMemberValue("parallel")] Parallel,
}

/// <summary>
/// Controls when email notifications are sent to recipients.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<EmailNotificationPreference>))]
public enum EmailNotificationPreference
{
    /// <summary>An unrecognized preference returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Email at every step (default).</summary>
    [EnumMemberValue("all")] All,

    /// <summary>Email only when the envelope is fully completed.</summary>
    [EnumMemberValue("completion_only")] CompletionOnly,

    /// <summary>No email notifications.</summary>
    [EnumMemberValue("none")] None,
}

/// <summary>
/// Controls when WhatsApp notifications are sent to recipients (phone required).
/// </summary>
[JsonConverter(typeof(WireEnumConverter<WhatsappNotificationPreference>))]
public enum WhatsappNotificationPreference
{
    /// <summary>An unrecognized preference returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>WhatsApp at every step.</summary>
    [EnumMemberValue("all")] All,

    /// <summary>WhatsApp only when the envelope is fully completed.</summary>
    [EnumMemberValue("completion_only")] CompletionOnly,

    /// <summary>No WhatsApp notifications (default).</summary>
    [EnumMemberValue("none")] None,
}

/// <summary>
/// The type of an interactive form field.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<FieldType>))]
public enum FieldType
{
    /// <summary>An unrecognized field type returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Single-line text input.</summary>
    [EnumMemberValue("text")] Text,

    /// <summary>Multi-line text input.</summary>
    [EnumMemberValue("textarea")] Textarea,

    /// <summary>Email input.</summary>
    [EnumMemberValue("email")] Email,

    /// <summary>Numeric input.</summary>
    [EnumMemberValue("number")] Number,

    /// <summary>Date input.</summary>
    [EnumMemberValue("date")] Date,

    /// <summary>Checkbox.</summary>
    [EnumMemberValue("checkbox")] Checkbox,

    /// <summary>Radio button group.</summary>
    [EnumMemberValue("radio")] Radio,

    /// <summary>Dropdown / select.</summary>
    [EnumMemberValue("dropdown")] Dropdown,

    /// <summary>Signature field.</summary>
    [EnumMemberValue("signature")] Signature,
    /// <summary>An image field on the document.</summary>
    [EnumMemberValue("image")] Image,
    /// <summary>A stamp field placed on the PDF.</summary>
    [EnumMemberValue("stamp")] Stamp,
}

/// <summary>
/// Status of an individual recipient.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<RecipientStatus>))]
public enum RecipientStatus
{
    /// <summary>An unrecognized status returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Awaiting the recipient's action.</summary>
    [EnumMemberValue("pending")] Pending,

    /// <summary>The recipient has signed.</summary>
    [EnumMemberValue("signed")] Signed,

    /// <summary>The recipient approved the document.</summary>
    [EnumMemberValue("approved")] Approved,
    /// <summary>The recipient rejected the document.</summary>
    [EnumMemberValue("rejected")] Rejected,
    /// <summary>The deadline passed before this recipient acted.</summary>
    [EnumMemberValue("expired")] Expired,
}

/// <summary>
/// Lifecycle status of a template.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<TemplateStatus>))]
public enum TemplateStatus
{
    /// <summary>An unrecognized status returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Active and usable.</summary>
    [EnumMemberValue("active")] Active,

    /// <summary>Archived / retired.</summary>
    [EnumMemberValue("archived")] Archived,
}

/// <summary>
/// The kind of a credit transaction.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<CreditTransactionType>))]
public enum CreditTransactionType
{
    /// <summary>An unrecognized type returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Credits consumed.</summary>
    [EnumMemberValue("consume")] Consume,

    /// <summary>Credits added.</summary>
    [EnumMemberValue("add")] Add,

    /// <summary>Credits refunded.</summary>
    [EnumMemberValue("refund")] Refund,
}

/// <summary>
/// The origin of a credit transaction.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<CreditTransactionSource>))]
public enum CreditTransactionSource
{
    /// <summary>An unrecognized source returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Via the API.</summary>
    [EnumMemberValue("api")] Api,

    /// <summary>Via billing.</summary>
    [EnumMemberValue("billing")] Billing,
    /// <summary>A transaction initiated from the SignPad dashboard.</summary>
    [EnumMemberValue("dashboard")] Dashboard,
}

/// <summary>
/// Font family for text/checkbox field rendering.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<FieldFontFamily>))]
public enum FieldFontFamily
{
    /// <summary>An unrecognized font family returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Sans-serif font.</summary>
    [EnumMemberValue("sans-serif")] SansSerif,

    /// <summary>Serif font.</summary>
    [EnumMemberValue("serif")] Serif,

    /// <summary>Monospace font.</summary>
    [EnumMemberValue("monospace")] Monospace,
}

/// <summary>
/// Font weight for text field rendering.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<FieldFontWeight>))]
public enum FieldFontWeight
{
    /// <summary>An unrecognized font weight returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Normal weight.</summary>
    [EnumMemberValue("normal")] Normal,

    /// <summary>Bold weight.</summary>
    [EnumMemberValue("bold")] Bold,
}

/// <summary>
/// Font style for text field rendering.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<FieldFontStyle>))]
public enum FieldFontStyle
{
    /// <summary>An unrecognized font style returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Normal style.</summary>
    [EnumMemberValue("normal")] Normal,

    /// <summary>Italic style.</summary>
    [EnumMemberValue("italic")] Italic,
}

/// <summary>
/// Layout strategy for a radio group.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<RadioLayout>))]
public enum RadioLayout
{
    /// <summary>An unrecognized layout returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Lay options out from the field origin using direction/spacing.</summary>
    [EnumMemberValue("AUTO")] Auto,

    /// <summary>Use per-option page positions.</summary>
    [EnumMemberValue("MANUAL")] Manual,
}

/// <summary>
/// Stacking direction for an AUTO-layout radio group.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<RadioDirection>))]
public enum RadioDirection
{
    /// <summary>An unrecognized direction returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Stack options vertically.</summary>
    [EnumMemberValue("VERTICAL")] Vertical,

    /// <summary>Stack options horizontally.</summary>
    [EnumMemberValue("HORIZONTAL")] Horizontal,
}

/// <summary>
/// Placement of a text-based signature relative to the found text.
/// </summary>
[JsonConverter(typeof(WireEnumConverter<TextPlacementPosition>))]
public enum TextPlacementPosition
{
    /// <summary>An unrecognized position returned by a newer API version.</summary>
    Unknown = 0,

    /// <summary>Place the signature above the found text.</summary>
    [EnumMemberValue("above")] Above,

    /// <summary>Place the signature below the found text (default).</summary>
    [EnumMemberValue("below")] Below,
}
