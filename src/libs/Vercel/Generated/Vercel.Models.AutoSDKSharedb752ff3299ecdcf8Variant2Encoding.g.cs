
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant2Encoding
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
    public static class AutoSDKSharedb752ff3299ecdcf8Variant2EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant2Encoding value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant2Encoding.Json => "json",
                AutoSDKSharedb752ff3299ecdcf8Variant2Encoding.Proto => "proto",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant2Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKSharedb752ff3299ecdcf8Variant2Encoding.Json,
                "proto" => AutoSDKSharedb752ff3299ecdcf8Variant2Encoding.Proto,
                _ => null,
            };
        }
    }
}