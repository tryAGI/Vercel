
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode
    {
        /// <summary>
        ///
        /// </summary>
        TokenExchange,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2ModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode.TokenExchange => "token_exchange",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode? ToEnum(string value)
        {
            return value switch
            {
                "token_exchange" => AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode.TokenExchange,
                _ => null,
            };
        }
    }
}