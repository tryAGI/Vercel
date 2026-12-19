
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction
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
    public static class AutoSDKShared03d33be0e43013fdRulesetsRateLimitActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Challenge => "challenge",
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Deny => "deny",
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Log => "log",
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Challenge,
                "deny" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Deny,
                "log" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.Log,
                "rate_limit" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAction.RateLimit,
                _ => null,
            };
        }
    }
}