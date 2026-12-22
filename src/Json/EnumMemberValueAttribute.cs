namespace SignSecure.Json;

/// <summary>
/// Associates a C# enum member with its exact JSON wire string.
/// Applied to every value of the SDK's public enums so that idiomatic
/// PascalCase C# names serialize to the lowercase/snake_case constants the
/// SignSecure API expects on the wire.
/// </summary>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class EnumMemberValueAttribute : Attribute
{
    /// <summary>The exact JSON string this enum member maps to on the wire.</summary>
    public string Value { get; }

    /// <summary>Create the attribute with the given wire value.</summary>
    /// <param name="value">The exact JSON string for this enum member.</param>
    public EnumMemberValueAttribute(string value) => Value = value;
}
