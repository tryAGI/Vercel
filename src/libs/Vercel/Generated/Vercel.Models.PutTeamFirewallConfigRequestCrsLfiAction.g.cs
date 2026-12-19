
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestCrsLfiAction
    {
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
    public static class PutTeamFirewallConfigRequestCrsLfiActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestCrsLfiAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestCrsLfiAction.Deny => "deny",
                PutTeamFirewallConfigRequestCrsLfiAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestCrsLfiAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => PutTeamFirewallConfigRequestCrsLfiAction.Deny,
                "log" => PutTeamFirewallConfigRequestCrsLfiAction.Log,
                _ => null,
            };
        }
    }
}