
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant2AuthVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant2AuthVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant2AuthVariant1Type value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant2AuthVariant1Type.Oidc => "oidc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant2AuthVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => AutoSDKShared7e812aacec58dacbVariant2AuthVariant1Type.Oidc,
                _ => null,
            };
        }
    }
}