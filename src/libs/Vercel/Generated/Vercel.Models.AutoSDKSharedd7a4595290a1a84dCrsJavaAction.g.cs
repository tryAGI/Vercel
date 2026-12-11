
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dCrsJavaAction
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
    public static class AutoSDKSharedd7a4595290a1a84dCrsJavaActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dCrsJavaAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dCrsJavaAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dCrsJavaAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dCrsJavaAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKSharedd7a4595290a1a84dCrsJavaAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dCrsJavaAction.Log,
                _ => null,
            };
        }
    }
}