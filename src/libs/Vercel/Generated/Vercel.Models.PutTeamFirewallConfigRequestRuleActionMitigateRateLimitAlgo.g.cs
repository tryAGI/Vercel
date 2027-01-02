
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo
    {
        /// <summary>
        ///
        /// </summary>
        FixedWindow,
        /// <summary>
        ///
        /// </summary>
        TokenBucket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgoExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo.FixedWindow => "fixed_window",
                PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo.TokenBucket => "token_bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo? ToEnum(string value)
        {
            return value switch
            {
                "fixed_window" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo.FixedWindow,
                "token_bucket" => PutTeamFirewallConfigRequestRuleActionMitigateRateLimitAlgo.TokenBucket,
                _ => null,
            };
        }
    }
}