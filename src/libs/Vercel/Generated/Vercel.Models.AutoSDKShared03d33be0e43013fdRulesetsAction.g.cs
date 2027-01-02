
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdRulesetsAction
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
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
        /// <summary>
        ///
        /// </summary>
        RateLimit,
        /// <summary>
        ///
        /// </summary>
        Redirect,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared03d33be0e43013fdRulesetsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdRulesetsAction value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdRulesetsAction.Allow => "allow",
                AutoSDKShared03d33be0e43013fdRulesetsAction.Bypass => "bypass",
                AutoSDKShared03d33be0e43013fdRulesetsAction.Challenge => "challenge",
                AutoSDKShared03d33be0e43013fdRulesetsAction.Deny => "deny",
                AutoSDKShared03d33be0e43013fdRulesetsAction.Log => "log",
                AutoSDKShared03d33be0e43013fdRulesetsAction.RateLimit => "rate_limit",
                AutoSDKShared03d33be0e43013fdRulesetsAction.Redirect => "redirect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdRulesetsAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => AutoSDKShared03d33be0e43013fdRulesetsAction.Allow,
                "bypass" => AutoSDKShared03d33be0e43013fdRulesetsAction.Bypass,
                "challenge" => AutoSDKShared03d33be0e43013fdRulesetsAction.Challenge,
                "deny" => AutoSDKShared03d33be0e43013fdRulesetsAction.Deny,
                "log" => AutoSDKShared03d33be0e43013fdRulesetsAction.Log,
                "rate_limit" => AutoSDKShared03d33be0e43013fdRulesetsAction.RateLimit,
                "redirect" => AutoSDKShared03d33be0e43013fdRulesetsAction.Redirect,
                _ => null,
            };
        }
    }
}