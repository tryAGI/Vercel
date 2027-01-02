
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant1Compression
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
    public static class AutoSDKShared7e812aacec58dacbVariant1CompressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant1Compression value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant1Compression.Gzip => "gzip",
                AutoSDKShared7e812aacec58dacbVariant1Compression.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant1Compression? ToEnum(string value)
        {
            return value switch
            {
                "gzip" => AutoSDKShared7e812aacec58dacbVariant1Compression.Gzip,
                "none" => AutoSDKShared7e812aacec58dacbVariant1Compression.None,
                _ => null,
            };
        }
    }
}