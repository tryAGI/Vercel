
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dLogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd7a4595290a1a84dLogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dLogHeaders value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dLogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dLogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKSharedd7a4595290a1a84dLogHeaders.Multiply,
                _ => null,
            };
        }
    }
}