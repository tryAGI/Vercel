
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestCrsXssAction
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
    public static class PutTeamFirewallConfigRequestCrsXssActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestCrsXssAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestCrsXssAction.Deny => "deny",
                PutTeamFirewallConfigRequestCrsXssAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestCrsXssAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => PutTeamFirewallConfigRequestCrsXssAction.Deny,
                "log" => PutTeamFirewallConfigRequestCrsXssAction.Log,
                _ => null,
            };
        }
    }
}