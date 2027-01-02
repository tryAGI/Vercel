
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestCrsSdAction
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
    public static class PutTeamFirewallConfigRequestCrsSdActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestCrsSdAction value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestCrsSdAction.Deny => "deny",
                PutTeamFirewallConfigRequestCrsSdAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestCrsSdAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => PutTeamFirewallConfigRequestCrsSdAction.Deny,
                "log" => PutTeamFirewallConfigRequestCrsSdAction.Log,
                _ => null,
            };
        }
    }
}