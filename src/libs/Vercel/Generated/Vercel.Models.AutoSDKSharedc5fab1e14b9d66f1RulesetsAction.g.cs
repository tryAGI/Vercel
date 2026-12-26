
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1RulesetsAction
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
    public static class AutoSDKSharedc5fab1e14b9d66f1RulesetsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1RulesetsAction value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Allow => "allow",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Bypass => "bypass",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Challenge => "challenge",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Deny => "deny",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Log => "log",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.RateLimit => "rate_limit",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Redirect => "redirect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1RulesetsAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Allow,
                "bypass" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Bypass,
                "challenge" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Challenge,
                "deny" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Deny,
                "log" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Log,
                "rate_limit" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.RateLimit,
                "redirect" => AutoSDKSharedc5fab1e14b9d66f1RulesetsAction.Redirect,
                _ => null,
            };
        }
    }
}