
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant1Encoding
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        Ndjson,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant1EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant1Encoding value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant1Encoding.Json => "json",
                AutoSDKShared7e812aacec58dacbVariant1Encoding.Ndjson => "ndjson",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant1Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKShared7e812aacec58dacbVariant1Encoding.Json,
                "ndjson" => AutoSDKShared7e812aacec58dacbVariant1Encoding.Ndjson,
                _ => null,
            };
        }
    }
}