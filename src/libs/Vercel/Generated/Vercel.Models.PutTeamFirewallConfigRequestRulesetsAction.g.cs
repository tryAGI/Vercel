
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRulesetsAction
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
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
    public static class PutTeamFirewallConfigRequestRulesetsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRulesetsAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRulesetsAction.Allow => "allow",
                PutTeamFirewallConfigRequestRulesetsAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestRulesetsAction.Deny => "deny",
                PutTeamFirewallConfigRequestRulesetsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRulesetsAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => PutTeamFirewallConfigRequestRulesetsAction.Allow,
                "challenge" => PutTeamFirewallConfigRequestRulesetsAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestRulesetsAction.Deny,
                "log" => PutTeamFirewallConfigRequestRulesetsAction.Log,
                _ => null,
            };
        }
    }
}