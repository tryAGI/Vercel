
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRuleActionMitigateAction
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
    public static class PutTeamFirewallConfigRequestRuleActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRuleActionMitigateAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRuleActionMitigateAction.Bypass => "bypass",
                PutTeamFirewallConfigRequestRuleActionMitigateAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestRuleActionMitigateAction.Deny => "deny",
                PutTeamFirewallConfigRequestRuleActionMitigateAction.Log => "log",
                PutTeamFirewallConfigRequestRuleActionMitigateAction.RateLimit => "rate_limit",
                PutTeamFirewallConfigRequestRuleActionMitigateAction.Redirect => "redirect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRuleActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => PutTeamFirewallConfigRequestRuleActionMitigateAction.Bypass,
                "challenge" => PutTeamFirewallConfigRequestRuleActionMitigateAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestRuleActionMitigateAction.Deny,
                "log" => PutTeamFirewallConfigRequestRuleActionMitigateAction.Log,
                "rate_limit" => PutTeamFirewallConfigRequestRuleActionMitigateAction.RateLimit,
                "redirect" => PutTeamFirewallConfigRequestRuleActionMitigateAction.Redirect,
                _ => null,
            };
        }
    }
}