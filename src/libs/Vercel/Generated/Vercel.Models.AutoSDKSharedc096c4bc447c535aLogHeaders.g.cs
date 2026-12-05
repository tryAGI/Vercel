
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aLogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc096c4bc447c535aLogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aLogHeaders value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aLogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aLogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKSharedc096c4bc447c535aLogHeaders.Multiply,
                _ => null,
            };
        }
    }
}