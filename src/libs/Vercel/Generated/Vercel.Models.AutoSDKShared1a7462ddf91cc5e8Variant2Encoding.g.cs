
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant2Encoding
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        Proto,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant2EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant2Encoding value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant2Encoding.Json => "json",
                AutoSDKShared1a7462ddf91cc5e8Variant2Encoding.Proto => "proto",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant2Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKShared1a7462ddf91cc5e8Variant2Encoding.Json,
                "proto" => AutoSDKShared1a7462ddf91cc5e8Variant2Encoding.Proto,
                _ => null,
            };
        }
    }
}