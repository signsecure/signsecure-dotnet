using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Optional validation rules applied when a recipient fills a field.
/// </summary>
public sealed record FieldValidationRules
{
    /// <summary>Minimum numeric value (for <c>number</c> fields).</summary>
    [JsonPropertyName("min")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Min { get; init; }

    /// <summary>Maximum numeric value (for <c>number</c> fields).</summary>
    [JsonPropertyName("max")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Max { get; init; }

    /// <summary>Regular expression the value must match.</summary>
    [JsonPropertyName("pattern")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Pattern { get; init; }

    /// <summary>Minimum text length.</summary>
    [JsonPropertyName("minLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinLength { get; init; }

    /// <summary>Maximum text length (also enforced by the PDF engine).</summary>
    [JsonPropertyName("maxLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxLength { get; init; }
}

/// <summary>
/// A single option within a <see cref="RadioGroupConfig"/>.
/// </summary>
public sealed record RadioOption
{
    /// <summary>Stored value when this option is selected (required).</summary>
    [JsonPropertyName("value")] public string Value { get; init; } = string.Empty;

    /// <summary>Text rendered next to the radio button. Defaults to <see cref="Value"/>.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    /// <summary>Page for this option (MANUAL layout only).</summary>
    [JsonPropertyName("pageNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageNumber { get; init; }

    /// <summary>Horizontal position in PDF points (MANUAL layout only).</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Vertical position in PDF points (MANUAL layout only).</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }

    /// <summary>Option width in PDF points (MANUAL layout only).</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Option height in PDF points (MANUAL layout only).</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }
}

/// <summary>
/// Configuration for a <c>radio</c> field.
/// </summary>
public sealed record RadioGroupConfig
{
    /// <summary>The radio options (required).</summary>
    [JsonPropertyName("options")]
    public IReadOnlyList<RadioOption> Options { get; init; } = Array.Empty<RadioOption>();

    /// <summary>Layout strategy (<c>AUTO</c> default, or <c>MANUAL</c>).</summary>
    [JsonPropertyName("layout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RadioLayout? Layout { get; init; }

    /// <summary>Stacking direction for AUTO layout.</summary>
    [JsonPropertyName("direction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RadioDirection? Direction { get; init; }

    /// <summary>Origin-to-origin stride between consecutive options, in PDF points.</summary>
    [JsonPropertyName("spacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Spacing { get; init; }

    /// <summary>Diameter of the radio button in PDF points.</summary>
    [JsonPropertyName("radioSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RadioSize { get; init; }

    /// <summary>Font size for the option labels.</summary>
    [JsonPropertyName("labelFontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LabelFontSize { get; init; }
}

/// <summary>
/// A form field to add to an envelope.
/// </summary>
public sealed record FormFieldInput
{
    /// <summary>The field type (required).</summary>
    [JsonPropertyName("type")] public FieldType Type { get; init; }

    /// <summary>Unique key for the field within the envelope (required).</summary>
    [JsonPropertyName("fieldKey")] public string FieldKey { get; init; } = string.Empty;

    /// <summary>1-indexed page number (required, minimum 1).</summary>
    [JsonPropertyName("pageNumber")] public int PageNumber { get; init; }

    /// <summary>Horizontal offset in PDF points from the left edge (required).</summary>
    [JsonPropertyName("x")] public double X { get; init; }

    /// <summary>Vertical offset in PDF points from the top edge (required).</summary>
    [JsonPropertyName("y")] public double Y { get; init; }

    /// <summary>Field width in PDF points (required).</summary>
    [JsonPropertyName("width")] public double Width { get; init; }

    /// <summary>Field height in PDF points (required).</summary>
    [JsonPropertyName("height")] public double Height { get; init; }

    /// <summary>Field label. Required for checkbox fields when <see cref="ShowLabel"/> is true.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    /// <summary>Whether the field is required (default false).</summary>
    [JsonPropertyName("required")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Required { get; init; }

    /// <summary>Placeholder text.</summary>
    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Placeholder { get; init; }

    /// <summary>Assigns the field to a recipient (must exist on the envelope).</summary>
    [JsonPropertyName("recipientId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RecipientId { get; init; }

    /// <summary>Pre-filled value (string, number, or boolean).</summary>
    [JsonPropertyName("defaultValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? DefaultValue { get; init; }

    /// <summary>Render as multi-line text box (text/textarea).</summary>
    [JsonPropertyName("multiline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Multiline { get; init; }

    /// <summary>Render the label next to the checkbox (checkbox).</summary>
    [JsonPropertyName("showLabel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowLabel { get; init; }

    /// <summary>Choices for dropdown fields.</summary>
    [JsonPropertyName("options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Options { get; init; }

    /// <summary>Radio group configuration (radio).</summary>
    [JsonPropertyName("radioGroup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RadioGroupConfig? RadioGroup { get; init; }

    /// <summary>Validation rules.</summary>
    [JsonPropertyName("validation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldValidationRules? Validation { get; init; }

    /// <summary>Whether the field is read-only (default false).</summary>
    [JsonPropertyName("readOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReadOnly { get; init; }

    /// <summary>Text font family.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldFontFamily? FontFamily { get; init; }

    /// <summary>Text font weight.</summary>
    [JsonPropertyName("fontWeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldFontWeight? FontWeight { get; init; }

    /// <summary>Text font style.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldFontStyle? FontStyle { get; init; }

    /// <summary>Text font size in points (6–72). Auto-sized when omitted.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Text color as a hex string (e.g. <c>#1a1a1a</c>).</summary>
    [JsonPropertyName("textColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextColor { get; init; }

    /// <summary>Checkbox glyph size in PDF points (checkbox).</summary>
    [JsonPropertyName("checkboxSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CheckboxSize { get; init; }

    /// <summary>Font size of the checkbox label (8–24).</summary>
    [JsonPropertyName("checkboxLabelFontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CheckboxLabelFontSize { get; init; }
}

/// <summary>
/// A form field as returned by the API. Mirrors <see cref="FormFieldInput"/>
/// plus a server-assigned <see cref="Id"/>.
/// </summary>
public sealed record FormField
{
    /// <summary>The field's unique id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The field type.</summary>
    [JsonPropertyName("type")] public FieldType Type { get; init; }

    /// <summary>Unique key for the field within the envelope.</summary>
    [JsonPropertyName("fieldKey")] public string FieldKey { get; init; } = string.Empty;

    /// <summary>1-indexed page number.</summary>
    [JsonPropertyName("pageNumber")] public int PageNumber { get; init; }

    /// <summary>Horizontal offset in PDF points from the left edge.</summary>
    [JsonPropertyName("x")] public double X { get; init; }

    /// <summary>Vertical offset in PDF points from the top edge.</summary>
    [JsonPropertyName("y")] public double Y { get; init; }

    /// <summary>Field width in PDF points.</summary>
    [JsonPropertyName("width")] public double Width { get; init; }

    /// <summary>Field height in PDF points.</summary>
    [JsonPropertyName("height")] public double Height { get; init; }

    /// <summary>Field label.</summary>
    [JsonPropertyName("label")] public string? Label { get; init; }

    /// <summary>Whether the field is required.</summary>
    [JsonPropertyName("required")] public bool? Required { get; init; }

    /// <summary>Whether the field is read-only.</summary>
    [JsonPropertyName("readOnly")] public bool? ReadOnly { get; init; }

    /// <summary>The recipient the field is assigned to.</summary>
    [JsonPropertyName("recipientId")] public string? RecipientId { get; init; }

    /// <summary>The pre-filled value, if any.</summary>
    [JsonPropertyName("defaultValue")] public JsonElement? DefaultValue { get; init; }

    /// <summary>Placeholder text.</summary>
    [JsonPropertyName("placeholder")] public string? Placeholder { get; init; }

    /// <summary>Choices for dropdown fields.</summary>
    [JsonPropertyName("options")] public IReadOnlyList<string>? Options { get; init; }

    /// <summary>Validation rules.</summary>
    [JsonPropertyName("validation")] public FieldValidationRules? Validation { get; init; }

    /// <summary>Whether the field is multi-line.</summary>
    [JsonPropertyName("multiline")] public bool? Multiline { get; init; }

    /// <summary>Whether the checkbox label is shown.</summary>
    [JsonPropertyName("showLabel")] public bool? ShowLabel { get; init; }

    /// <summary>Text font family.</summary>
    [JsonPropertyName("fontFamily")] public FieldFontFamily? FontFamily { get; init; }

    /// <summary>Text font weight.</summary>
    [JsonPropertyName("fontWeight")] public FieldFontWeight? FontWeight { get; init; }

    /// <summary>Text font style.</summary>
    [JsonPropertyName("fontStyle")] public FieldFontStyle? FontStyle { get; init; }

    /// <summary>Text font size.</summary>
    [JsonPropertyName("fontSize")] public double? FontSize { get; init; }

    /// <summary>Text color as a hex string.</summary>
    [JsonPropertyName("textColor")] public string? TextColor { get; init; }

    /// <summary>Checkbox glyph size.</summary>
    [JsonPropertyName("checkboxSize")] public double? CheckboxSize { get; init; }

    /// <summary>Checkbox label font size.</summary>
    [JsonPropertyName("checkboxLabelFontSize")] public double? CheckboxLabelFontSize { get; init; }

    /// <summary>Radio group configuration.</summary>
    [JsonPropertyName("radioGroup")] public RadioGroupConfig? RadioGroup { get; init; }
}

/// <summary>
/// Request body for saving (creating or replacing) form fields on an envelope.
/// </summary>
public sealed record SaveFieldsRequest
{
    /// <summary>The form fields to save (required).</summary>
    [JsonPropertyName("fields")]
    public IReadOnlyList<FormFieldInput> Fields { get; init; } = Array.Empty<FormFieldInput>();

    /// <summary>
    /// Whether to replace existing fields rather than append. Defaults to
    /// <c>true</c> (replace).
    /// </summary>
    [JsonPropertyName("replaceExisting")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReplaceExisting { get; init; }
}

/// <summary>
/// Response from saving form fields.
/// </summary>
public sealed record SaveFieldsResponse
{
    /// <summary>A human-readable confirmation message.</summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>The saved fields.</summary>
    [JsonPropertyName("fields")]
    public IReadOnlyList<FormField> Fields { get; init; } = Array.Empty<FormField>();

    /// <summary>The total number of fields on the envelope.</summary>
    [JsonPropertyName("total")] public int Total { get; init; }
}

/// <summary>
/// A filled form-field value as returned by <c>formFields.GetValues</c>.
/// </summary>
public sealed record FilledValue
{
    /// <summary>The filled-value record id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The id of the form field this value belongs to.</summary>
    [JsonPropertyName("fieldId")] public string FieldId { get; init; } = string.Empty;

    /// <summary>The id of the recipient who filled the value.</summary>
    [JsonPropertyName("recipientId")] public string? RecipientId { get; init; }

    /// <summary>The filled value (untyped — string, number, boolean, etc.).</summary>
    [JsonPropertyName("value")] public JsonElement? Value { get; init; }

    /// <summary>When the value was filled.</summary>
    [JsonPropertyName("filledAt")] public DateTimeOffset? FilledAt { get; init; }
}
