
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode
    {
        /// <summary>
        ///
        /// </summary>
        JwtBearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1ModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode.JwtBearer => "jwt_bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode? ToEnum(string value)
        {
            return value switch
            {
                "jwt_bearer" => AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode.JwtBearer,
                _ => null,
            };
        }
    }
}