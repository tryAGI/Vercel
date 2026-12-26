
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant1ValueAction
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
    public static class UpdateFirewallConfigRequestVariant1ValueActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant1ValueAction value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant1ValueAction.Allow => "allow",
                UpdateFirewallConfigRequestVariant1ValueAction.Challenge => "challenge",
                UpdateFirewallConfigRequestVariant1ValueAction.Deny => "deny",
                UpdateFirewallConfigRequestVariant1ValueAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant1ValueAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => UpdateFirewallConfigRequestVariant1ValueAction.Allow,
                "challenge" => UpdateFirewallConfigRequestVariant1ValueAction.Challenge,
                "deny" => UpdateFirewallConfigRequestVariant1ValueAction.Deny,
                "log" => UpdateFirewallConfigRequestVariant1ValueAction.Log,
                _ => null,
            };
        }
    }
}