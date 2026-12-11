
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dIpAction
    {
        /// <summary>
        ///
        /// </summary>
        Bypass,
        /// <summary>
        ///
        /// </summary>
        Challenge,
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
    public static class AutoSDKSharedd7a4595290a1a84dIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dIpAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dIpAction.Bypass => "bypass",
                AutoSDKSharedd7a4595290a1a84dIpAction.Challenge => "challenge",
                AutoSDKSharedd7a4595290a1a84dIpAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKSharedd7a4595290a1a84dIpAction.Bypass,
                "challenge" => AutoSDKSharedd7a4595290a1a84dIpAction.Challenge,
                "deny" => AutoSDKSharedd7a4595290a1a84dIpAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dIpAction.Log,
                _ => null,
            };
        }
    }
}