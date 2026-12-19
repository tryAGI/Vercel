
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction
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
    public static class PutTeamFirewallConfigRequestRuleActionMitigateRateLimitActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Deny => "deny",
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Log => "log",
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Deny,
                "log" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.Log,
                "rate_limit" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAction.RateLimit,
                _ => null,
            };
        }
    }
}