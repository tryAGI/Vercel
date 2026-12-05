
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dCrsXssAction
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
    public static class AutoSDKSharedc94f4f46e9071c6dCrsXssActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dCrsXssAction value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dCrsXssAction.Deny => "deny",
                AutoSDKSharedc94f4f46e9071c6dCrsXssAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dCrsXssAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKSharedc94f4f46e9071c6dCrsXssAction.Deny,
                "log" => AutoSDKSharedc94f4f46e9071c6dCrsXssAction.Log,
                _ => null,
            };
        }
    }
}