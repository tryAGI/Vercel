
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction
    {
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Challenge => "challenge",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Deny => "deny",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Log => "log",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Challenge,
                "deny" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Deny,
                "log" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.Log,
                "rate_limit" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAction.RateLimit,
                _ => null,
            };
        }
    }
}