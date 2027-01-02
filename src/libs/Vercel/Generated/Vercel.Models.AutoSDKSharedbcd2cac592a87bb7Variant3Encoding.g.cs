
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbcd2cac592a87bb7Variant3Encoding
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
    public static class AutoSDKSharedbcd2cac592a87bb7Variant3EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbcd2cac592a87bb7Variant3Encoding value)
        {
            return value switch
            {
                AutoSDKSharedbcd2cac592a87bb7Variant3Encoding.Json => "json",
                AutoSDKSharedbcd2cac592a87bb7Variant3Encoding.Ndjson => "ndjson",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbcd2cac592a87bb7Variant3Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKSharedbcd2cac592a87bb7Variant3Encoding.Json,
                "ndjson" => AutoSDKSharedbcd2cac592a87bb7Variant3Encoding.Ndjson,
                _ => null,
            };
        }
    }
}