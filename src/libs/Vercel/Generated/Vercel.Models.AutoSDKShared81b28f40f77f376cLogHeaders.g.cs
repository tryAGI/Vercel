
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cLogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared81b28f40f77f376cLogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cLogHeaders value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cLogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cLogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKShared81b28f40f77f376cLogHeaders.Multiply,
                _ => null,
            };
        }
    }
}