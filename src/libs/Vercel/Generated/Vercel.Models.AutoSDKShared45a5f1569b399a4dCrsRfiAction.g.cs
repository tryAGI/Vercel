
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dCrsRfiAction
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
    public static class AutoSDKShared45a5f1569b399a4dCrsRfiActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dCrsRfiAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dCrsRfiAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dCrsRfiAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dCrsRfiAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared45a5f1569b399a4dCrsRfiAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dCrsRfiAction.Log,
                _ => null,
            };
        }
    }
}