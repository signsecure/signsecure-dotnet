using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure.Json;

/// <summary>
/// A forward-compatible <see cref="System.Text.Json"/> converter for the SDK's
/// wire enums. Serializes each enum member using its <see cref="EnumMemberValueAttribute"/>
/// wire string and, on deserialization, maps any unrecognized string to the
/// enum's <c>Unknown</c> member (rather than throwing), so future server-side
/// enum additions never crash the client.
/// </summary>
/// <typeparam name="TEnum">The enum type to convert.</typeparam>
public sealed class WireEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    private static readonly ConcurrentDictionary<TEnum, string> ToWire = new();
    private static readonly ConcurrentDictionary<string, TEnum> FromWire =
        new(StringComparer.Ordinal);
    private static readonly TEnum UnknownValue;
    private static readonly bool HasUnknown;

    static WireEnumConverter()
    {
        foreach (var field in typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var value = (TEnum)field.GetValue(null)!;
            var attr = field.GetCustomAttribute<EnumMemberValueAttribute>();
            var wire = attr?.Value ?? field.Name;
            ToWire[value] = wire;
            FromWire[wire] = value;

            if (string.Equals(field.Name, "Unknown", StringComparison.Ordinal))
            {
                UnknownValue = value;
                HasUnknown = true;
            }
        }
    }

    /// <inheritdoc />
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var raw = reader.GetString();
        if (raw is not null && FromWire.TryGetValue(raw, out var known))
        {
            return known;
        }

        if (HasUnknown)
        {
            return UnknownValue;
        }

        throw new JsonException(
            $"Unrecognized value '{raw}' for enum {typeof(TEnum).Name} and no Unknown member is defined.");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        if (ToWire.TryGetValue(value, out var wire))
        {
            writer.WriteStringValue(wire);
            return;
        }

        writer.WriteStringValue(value.ToString());
    }
}

/// <summary>
/// Helper extensions for converting the SDK's wire enums to and from their exact
/// JSON string form — useful when building query strings for list filters.
/// </summary>
public static class WireEnum
{
    private static readonly ConcurrentDictionary<Type, Dictionary<Enum, string>> Cache = new();

    /// <summary>
    /// Return the exact JSON wire string for the given enum value (as declared
    /// via <see cref="EnumMemberValueAttribute"/>). Used for query-string filters.
    /// </summary>
    public static string ToWireString<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        var map = Cache.GetOrAdd(typeof(TEnum), static t =>
        {
            var d = new Dictionary<Enum, string>();
            foreach (var field in t.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var v = (Enum)field.GetValue(null)!;
                var attr = field.GetCustomAttribute<EnumMemberValueAttribute>();
                d[v] = attr?.Value ?? field.Name;
            }
            return d;
        });

        return map.TryGetValue(value, out var wire) ? wire : value.ToString();
    }
}
