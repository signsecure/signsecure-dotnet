using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Defines where a recipient's signature appears on the PDF. This is a
/// discriminated union on the <c>type</c> field: either a <see cref="TextPlacement"/>
/// (search for a string in the PDF) or a <see cref="CoordinatePlacement"/>
/// (exact page coordinates). Deserialize/serialize via <see cref="SignaturePlacementConverter"/>.
/// </summary>
[JsonConverter(typeof(SignaturePlacementConverter))]
public abstract record SignaturePlacement
{
    /// <summary>The discriminator value: <c>"text"</c> or <c>"coordinates"</c>.</summary>
    public abstract string Type { get; }
}

/// <summary>
/// Text-based signature placement: search for <see cref="SearchText"/> in the PDF
/// and place the signature relative to it. Valid for <c>electronic</c>,
/// <c>aadhaar_otp</c> and <c>aadhaar_biometric</c> signature methods.
/// </summary>
public sealed record TextPlacement : SignaturePlacement
{
    /// <inheritdoc />
    [JsonPropertyName("type")] public override string Type => "text";

    /// <summary>The text string to search for inside the PDF.</summary>
    [JsonPropertyName("searchText")] public string SearchText { get; init; } = string.Empty;

    /// <summary>
    /// Page numbers to search. Omit, pass an empty array, or pass <c>[0]</c> to
    /// search all pages. Example: <c>[1, 3]</c> searches only pages 1 and 3.
    /// </summary>
    [JsonPropertyName("pages")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? Pages { get; init; }

    /// <summary>Place the signature above or below the found text (default <c>below</c>).</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextPlacementPosition? Position { get; init; }

    /// <summary>Gap in PDF points between the found text and the signature (default 0).</summary>
    [JsonPropertyName("gap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Gap { get; init; }

    /// <summary>Signature width in PDF points (default 200).</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Signature height in PDF points (default 50).</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }
}

/// <summary>
/// Coordinate-based signature placement: place the signature at exact positions
/// on specific pages. Valid for all signature methods.
/// </summary>
public sealed record CoordinatePlacement : SignaturePlacement
{
    /// <inheritdoc />
    [JsonPropertyName("type")] public override string Type => "coordinates";

    /// <summary>The exact page positions where the signature is placed.</summary>
    [JsonPropertyName("positions")]
    public IReadOnlyList<SignaturePosition> Positions { get; init; } = Array.Empty<SignaturePosition>();
}

/// <summary>
/// A single exact placement position on a PDF page.
/// </summary>
public sealed record SignaturePosition
{
    /// <summary>1-indexed page number (minimum 1).</summary>
    [JsonPropertyName("pageNumber")] public int PageNumber { get; init; }

    /// <summary>Horizontal offset in PDF points from the left edge.</summary>
    [JsonPropertyName("x")] public double X { get; init; }

    /// <summary>Vertical offset in PDF points from the top edge.</summary>
    [JsonPropertyName("y")] public double Y { get; init; }

    /// <summary>Signature width in PDF points.</summary>
    [JsonPropertyName("width")] public double Width { get; init; }

    /// <summary>Signature height in PDF points.</summary>
    [JsonPropertyName("height")] public double Height { get; init; }
}

/// <summary>
/// <see cref="System.Text.Json"/> converter that (de)serializes
/// <see cref="SignaturePlacement"/> using its <c>type</c> discriminator.
/// </summary>
public sealed class SignaturePlacementConverter : JsonConverter<SignaturePlacement>
{
    /// <inheritdoc />
    public override SignaturePlacement? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var type = root.TryGetProperty("type", out var t) ? t.GetString() : null;

        return type switch
        {
            "text" => root.Deserialize<TextPlacement>(Inner(options)),
            "coordinates" => root.Deserialize<CoordinatePlacement>(Inner(options)),
            _ => throw new JsonException($"Unknown SignaturePlacement type '{type}'."),
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, SignaturePlacement value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case TextPlacement text:
                JsonSerializer.Serialize(writer, text, Inner(options));
                break;
            case CoordinatePlacement coords:
                JsonSerializer.Serialize(writer, coords, Inner(options));
                break;
            default:
                throw new JsonException($"Unsupported SignaturePlacement subtype {value.GetType().Name}.");
        }
    }

    // A sibling options instance without this converter, to avoid infinite recursion
    // when serializing the concrete subtypes.
    private static JsonSerializerOptions Inner(JsonSerializerOptions options)
    {
        var clone = new JsonSerializerOptions(options);
        for (var i = clone.Converters.Count - 1; i >= 0; i--)
        {
            if (clone.Converters[i] is SignaturePlacementConverter)
            {
                clone.Converters.RemoveAt(i);
            }
        }
        return clone;
    }
}
