
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRulesetActionMitigateAction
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutTeamFirewallConfigRequestRulesetActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRulesetActionMitigateAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRulesetActionMitigateAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestRulesetActionMitigateAction.Deny => "deny",
                PutTeamFirewallConfigRequestRulesetActionMitigateAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRulesetActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => PutTeamFirewallConfigRequestRulesetActionMitigateAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestRulesetActionMitigateAction.Deny,
                "log" => PutTeamFirewallConfigRequestRulesetActionMitigateAction.Log,
                _ => null,
            };
        }
    }
}