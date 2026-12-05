
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dIpAction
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
    public static class AutoSDKShared45a5f1569b399a4dIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dIpAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dIpAction.Bypass => "bypass",
                AutoSDKShared45a5f1569b399a4dIpAction.Challenge => "challenge",
                AutoSDKShared45a5f1569b399a4dIpAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKShared45a5f1569b399a4dIpAction.Bypass,
                "challenge" => AutoSDKShared45a5f1569b399a4dIpAction.Challenge,
                "deny" => AutoSDKShared45a5f1569b399a4dIpAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dIpAction.Log,
                _ => null,
            };
        }
    }
}