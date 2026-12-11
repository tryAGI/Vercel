
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum FilterProjectEnvsResponseVariant1ItemType
    {
        /// <summary>
        ///
        /// </summary>
        Encrypted,
        /// <summary>
        ///
        /// </summary>
        Plain,
        /// <summary>
        ///
        /// </summary>
        Secret,
        /// <summary>
        ///
        /// </summary>
        Sensitive,
        /// <summary>
        ///
        /// </summary>
        System,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FilterProjectEnvsResponseVariant1ItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterProjectEnvsResponseVariant1ItemType value)
        {
            return value switch
            {
                FilterProjectEnvsResponseVariant1ItemType.Encrypted => "encrypted",
                FilterProjectEnvsResponseVariant1ItemType.Plain => "plain",
                FilterProjectEnvsResponseVariant1ItemType.Secret => "secret",
                FilterProjectEnvsResponseVariant1ItemType.Sensitive => "sensitive",
                FilterProjectEnvsResponseVariant1ItemType.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterProjectEnvsResponseVariant1ItemType? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => FilterProjectEnvsResponseVariant1ItemType.Encrypted,
                "plain" => FilterProjectEnvsResponseVariant1ItemType.Plain,
                "secret" => FilterProjectEnvsResponseVariant1ItemType.Secret,
                "sensitive" => FilterProjectEnvsResponseVariant1ItemType.Sensitive,
                "system" => FilterProjectEnvsResponseVariant1ItemType.System,
                _ => null,
            };
        }
    }
}