
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant1AuthVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant1AuthVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant1AuthVariant2Type value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant1AuthVariant2Type.Oidc => "oidc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant1AuthVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => AutoSDKShared7e812aacec58dacbVariant1AuthVariant2Type.Oidc,
                _ => null,
            };
        }
    }
}