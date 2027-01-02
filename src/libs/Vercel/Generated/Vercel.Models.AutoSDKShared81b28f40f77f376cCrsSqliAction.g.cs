
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cCrsSqliAction
    {
        /// <summary>
        ///
        /// </summary>
        Deny,
        /// <summary>
        ///
        /// </summary>
        Log,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared81b28f40f77f376cCrsSqliActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cCrsSqliAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cCrsSqliAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cCrsSqliAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cCrsSqliAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared81b28f40f77f376cCrsSqliAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cCrsSqliAction.Log,
                _ => null,
            };
        }
    }
}