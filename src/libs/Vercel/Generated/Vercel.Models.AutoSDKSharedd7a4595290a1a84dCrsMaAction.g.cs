
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dCrsMaAction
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
    public static class AutoSDKSharedd7a4595290a1a84dCrsMaActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dCrsMaAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dCrsMaAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dCrsMaAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dCrsMaAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKSharedd7a4595290a1a84dCrsMaAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dCrsMaAction.Log,
                _ => null,
            };
        }
    }
}