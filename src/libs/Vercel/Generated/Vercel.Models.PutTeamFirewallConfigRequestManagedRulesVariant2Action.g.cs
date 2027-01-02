
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestManagedRulesVariant2Action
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
    public static class PutTeamFirewallConfigRequestManagedRulesVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestManagedRulesVariant2Action value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestManagedRulesVariant2Action.Challenge => "challenge",
                PutTeamFirewallConfigRequestManagedRulesVariant2Action.Deny => "deny",
                PutTeamFirewallConfigRequestManagedRulesVariant2Action.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestManagedRulesVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => PutTeamFirewallConfigRequestManagedRulesVariant2Action.Challenge,
                "deny" => PutTeamFirewallConfigRequestManagedRulesVariant2Action.Deny,
                "log" => PutTeamFirewallConfigRequestManagedRulesVariant2Action.Log,
                _ => null,
            };
        }
    }
}