
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant1Encoding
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
    public static class AutoSDKShared1a7462ddf91cc5e8Variant1EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant1Encoding value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant1Encoding.Json => "json",
                AutoSDKShared1a7462ddf91cc5e8Variant1Encoding.Ndjson => "ndjson",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant1Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKShared1a7462ddf91cc5e8Variant1Encoding.Json,
                "ndjson" => AutoSDKShared1a7462ddf91cc5e8Variant1Encoding.Ndjson,
                _ => null,
            };
        }
    }
}