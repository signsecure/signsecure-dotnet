using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// Shared <see cref="System.Text.Json"/> configuration for the SDK. All request
/// and response bodies are (de)serialized with these options so that wire keys,
/// enums, and null-handling behave consistently.
/// </summary>
public static class Serialization
{
    /// <summary>
    /// The canonical <see cref="JsonSerializerOptions"/> used by the SDK.
    /// Property names come from explicit <see cref="JsonPropertyNameAttribute"/>
    /// annotations (exact wire camelCase), nulls are omitted on write, and the
    /// SDK's wire-enum converters are registered via the model attributes.
    /// </summary>
    public static readonly JsonSerializerOptions Options = Create();

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            WriteIndented = false,
        };
        return options;
    }
}
