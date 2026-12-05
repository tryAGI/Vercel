
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dCrsLfiAction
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
    public static class AutoSDKShared45a5f1569b399a4dCrsLfiActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dCrsLfiAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dCrsLfiAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dCrsLfiAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dCrsLfiAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared45a5f1569b399a4dCrsLfiAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dCrsLfiAction.Log,
                _ => null,
            };
        }
    }
}