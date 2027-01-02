
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction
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
    public static class PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Deny => "deny",
                PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Deny,
                "log" => PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroupsAction.Log,
                _ => null,
            };
        }
    }
}