
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Http,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant1Type value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant1Type.Http => "http",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "http" => AutoSDKShared7e812aacec58dacbVariant1Type.Http,
                _ => null,
            };
        }
    }
}