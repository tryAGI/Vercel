
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant2Encoding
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
    public static class AutoSDKShared7e812aacec58dacbVariant2EncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant2Encoding value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant2Encoding.Json => "json",
                AutoSDKShared7e812aacec58dacbVariant2Encoding.Proto => "proto",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant2Encoding? ToEnum(string value)
        {
            return value switch
            {
                "json" => AutoSDKShared7e812aacec58dacbVariant2Encoding.Json,
                "proto" => AutoSDKShared7e812aacec58dacbVariant2Encoding.Proto,
                _ => null,
            };
        }
    }
}