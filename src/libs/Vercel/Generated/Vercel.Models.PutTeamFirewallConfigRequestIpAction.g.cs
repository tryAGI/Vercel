
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestIpAction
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutTeamFirewallConfigRequestIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestIpAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestIpAction.Bypass => "bypass",
                PutTeamFirewallConfigRequestIpAction.Challenge => "challenge",
                PutTeamFirewallConfigRequestIpAction.Deny => "deny",
                PutTeamFirewallConfigRequestIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => PutTeamFirewallConfigRequestIpAction.Bypass,
                "challenge" => PutTeamFirewallConfigRequestIpAction.Challenge,
                "deny" => PutTeamFirewallConfigRequestIpAction.Deny,
                "log" => PutTeamFirewallConfigRequestIpAction.Log,
                _ => null,
            };
        }
    }
}