
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbcd2cac592a87bb7Variant1Compression
    {
        /// <summary>
        ///
        /// </summary>
        Gzip,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedbcd2cac592a87bb7Variant1CompressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbcd2cac592a87bb7Variant1Compression value)
        {
            return value switch
            {
                AutoSDKSharedbcd2cac592a87bb7Variant1Compression.Gzip => "gzip",
                AutoSDKSharedbcd2cac592a87bb7Variant1Compression.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbcd2cac592a87bb7Variant1Compression? ToEnum(string value)
        {
            return value switch
            {
                "gzip" => AutoSDKSharedbcd2cac592a87bb7Variant1Compression.Gzip,
                "none" => AutoSDKSharedbcd2cac592a87bb7Variant1Compression.None,
                _ => null,
            };
        }
    }
}