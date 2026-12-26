
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706LogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared2586402c61a23706LogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706LogHeaders value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706LogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706LogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKShared2586402c61a23706LogHeaders.Multiply,
                _ => null,
            };
        }
    }
}