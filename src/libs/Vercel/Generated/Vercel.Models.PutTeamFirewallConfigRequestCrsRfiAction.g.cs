
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestCrsRfiAction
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
    public static class PutTeamFirewallConfigRequestCrsRfiActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestCrsRfiAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestCrsRfiAction.Deny => "deny",
                PutTeamFirewallConfigRequestCrsRfiAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestCrsRfiAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => PutTeamFirewallConfigRequestCrsRfiAction.Deny,
                "log" => PutTeamFirewallConfigRequestCrsRfiAction.Log,
                _ => null,
            };
        }
    }
}