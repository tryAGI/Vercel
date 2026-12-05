
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dCrsSqliAction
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
    public static class AutoSDKSharedc94f4f46e9071c6dCrsSqliActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dCrsSqliAction value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dCrsSqliAction.Deny => "deny",
                AutoSDKSharedc94f4f46e9071c6dCrsSqliAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dCrsSqliAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKSharedc94f4f46e9071c6dCrsSqliAction.Deny,
                "log" => AutoSDKSharedc94f4f46e9071c6dCrsSqliAction.Log,
                _ => null,
            };
        }
    }
}