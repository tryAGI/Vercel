
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared57a368271f301217FilterV2FilterVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Kql,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared57a368271f301217FilterV2FilterVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared57a368271f301217FilterV2FilterVariant3Type value)
        {
            return value switch
            {
                AutoSDKShared57a368271f301217FilterV2FilterVariant3Type.Kql => "kql",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared57a368271f301217FilterV2FilterVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "kql" => AutoSDKShared57a368271f301217FilterV2FilterVariant3Type.Kql,
                _ => null,
            };
        }
    }
}