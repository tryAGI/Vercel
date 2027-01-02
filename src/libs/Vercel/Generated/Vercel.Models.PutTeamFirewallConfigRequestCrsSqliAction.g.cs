
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestCrsSqliAction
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
    public static class PutTeamFirewallConfigRequestCrsSqliActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestCrsSqliAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestCrsSqliAction.Deny => "deny",
                PutTeamFirewallConfigRequestCrsSqliAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestCrsSqliAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => PutTeamFirewallConfigRequestCrsSqliAction.Deny,
                "log" => PutTeamFirewallConfigRequestCrsSqliAction.Log,
                _ => null,
            };
        }
    }
}