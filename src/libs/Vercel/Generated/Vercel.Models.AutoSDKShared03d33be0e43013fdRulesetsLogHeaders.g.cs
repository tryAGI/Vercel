
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdRulesetsLogHeaders
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared03d33be0e43013fdRulesetsLogHeadersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdRulesetsLogHeaders value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdRulesetsLogHeaders.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdRulesetsLogHeaders? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKShared03d33be0e43013fdRulesetsLogHeaders.Multiply,
                _ => null,
            };
        }
    }
}