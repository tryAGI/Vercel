
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dCrsXssAction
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
    public static class AutoSDKShared45a5f1569b399a4dCrsXssActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dCrsXssAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dCrsXssAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dCrsXssAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dCrsXssAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared45a5f1569b399a4dCrsXssAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dCrsXssAction.Log,
                _ => null,
            };
        }
    }
}