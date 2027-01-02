
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dCrsRfiAction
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
    public static class AutoSDKSharedd7a4595290a1a84dCrsRfiActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dCrsRfiAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dCrsRfiAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dCrsRfiAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dCrsRfiAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKSharedd7a4595290a1a84dCrsRfiAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dCrsRfiAction.Log,
                _ => null,
            };
        }
    }
}