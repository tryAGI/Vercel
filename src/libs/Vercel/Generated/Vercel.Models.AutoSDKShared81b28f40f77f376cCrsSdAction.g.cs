
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cCrsSdAction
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
    public static class AutoSDKShared81b28f40f77f376cCrsSdActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cCrsSdAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cCrsSdAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cCrsSdAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cCrsSdAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared81b28f40f77f376cCrsSdAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cCrsSdAction.Log,
                _ => null,
            };
        }
    }
}