
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dIpAction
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
    public static class AutoSDKSharedc94f4f46e9071c6dIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dIpAction value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dIpAction.Bypass => "bypass",
                AutoSDKSharedc94f4f46e9071c6dIpAction.Challenge => "challenge",
                AutoSDKSharedc94f4f46e9071c6dIpAction.Deny => "deny",
                AutoSDKSharedc94f4f46e9071c6dIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKSharedc94f4f46e9071c6dIpAction.Bypass,
                "challenge" => AutoSDKSharedc94f4f46e9071c6dIpAction.Challenge,
                "deny" => AutoSDKSharedc94f4f46e9071c6dIpAction.Deny,
                "log" => AutoSDKSharedc94f4f46e9071c6dIpAction.Log,
                _ => null,
            };
        }
    }
}