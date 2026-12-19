
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1LogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc5fab1e14b9d66f1LogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1LogHeaders value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1LogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1LogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKSharedc5fab1e14b9d66f1LogHeaders.Multiply,
                _ => null,
            };
        }
    }
}