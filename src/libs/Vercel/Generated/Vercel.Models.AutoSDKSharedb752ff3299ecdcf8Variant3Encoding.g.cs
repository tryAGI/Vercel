
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant3Encoding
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
    public static class AutoSDKSharedb752ff3299ecdcf8Variant3EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant3Encoding value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant3Encoding.Json => "json",
                AutoSDKSharedb752ff3299ecdcf8Variant3Encoding.Ndjson => "ndjson",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant3Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKSharedb752ff3299ecdcf8Variant3Encoding.Json,
                "ndjson" => AutoSDKSharedb752ff3299ecdcf8Variant3Encoding.Ndjson,
                _ => null,
            };
        }
    }
}