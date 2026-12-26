
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant1AuthVariant1Mode
    {
        /// <summary>
        ///
        /// </summary>
        JwtBearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant1AuthVariant1ModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant1AuthVariant1Mode value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant1AuthVariant1Mode.JwtBearer => "jwt_bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant1AuthVariant1Mode? ToEnum(string value)
        {
            return value switch
            {
                "jwt_bearer" => AutoSDKShared7e812aacec58dacbVariant1AuthVariant1Mode.JwtBearer,
                _ => null,
            };
        }
    }
}