
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant1Compression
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
    public static class AutoSDKShared1a7462ddf91cc5e8Variant1CompressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant1Compression value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant1Compression.Gzip => "gzip",
                AutoSDKShared1a7462ddf91cc5e8Variant1Compression.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant1Compression? ToEnum(string value)
        {
            return value switch
            {
                "gzip" => AutoSDKShared1a7462ddf91cc5e8Variant1Compression.Gzip,
                "none" => AutoSDKShared1a7462ddf91cc5e8Variant1Compression.None,
                _ => null,
            };
        }
    }
}