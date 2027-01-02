
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant10ValueAction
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
    public static class UpdateFirewallConfigRequestVariant10ValueActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant10ValueAction value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant10ValueAction.Bypass => "bypass",
                UpdateFirewallConfigRequestVariant10ValueAction.Challenge => "challenge",
                UpdateFirewallConfigRequestVariant10ValueAction.Deny => "deny",
                UpdateFirewallConfigRequestVariant10ValueAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant10ValueAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => UpdateFirewallConfigRequestVariant10ValueAction.Bypass,
                "challenge" => UpdateFirewallConfigRequestVariant10ValueAction.Challenge,
                "deny" => UpdateFirewallConfigRequestVariant10ValueAction.Deny,
                "log" => UpdateFirewallConfigRequestVariant10ValueAction.Log,
                _ => null,
            };
        }
    }
}