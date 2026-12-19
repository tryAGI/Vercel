
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant2AuthVariant2Mode
    {
        /// <summary>
        ///
        /// </summary>
        TokenExchange,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant2AuthVariant2ModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant2AuthVariant2Mode value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant2AuthVariant2Mode.TokenExchange => "token_exchange",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant2AuthVariant2Mode? ToEnum(string value)
        {
            return value switch
            {
                "token_exchange" => AutoSDKShared7e812aacec58dacbVariant2AuthVariant2Mode.TokenExchange,
                _ => null,
            };
        }
    }
}