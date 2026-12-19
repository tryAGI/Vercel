
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant1Compression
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
    public static class AutoSDKSharedb752ff3299ecdcf8Variant1CompressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant1Compression value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant1Compression.Gzip => "gzip",
                AutoSDKSharedb752ff3299ecdcf8Variant1Compression.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant1Compression? ToEnum(string value)
        {
            return value switch
            {
                "gzip" => AutoSDKSharedb752ff3299ecdcf8Variant1Compression.Gzip,
                "none" => AutoSDKSharedb752ff3299ecdcf8Variant1Compression.None,
                _ => null,
            };
        }
    }
}