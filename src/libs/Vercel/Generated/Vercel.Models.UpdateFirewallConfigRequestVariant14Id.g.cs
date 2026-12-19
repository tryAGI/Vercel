
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant14Id
    {
        /// <summary>
        ///
        /// </summary>
        AiBots,
        /// <summary>
        ///
        /// </summary>
        BotFilter,
        /// <summary>
        ///
        /// </summary>
        BotProtection,
        /// <summary>
        ///
        /// </summary>
        Owasp,
        /// <summary>
        ///
        /// </summary>
        TrafficSources,
        /// <summary>
        ///
        /// </summary>
        VercelRuleset,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant14IdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant14Id value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant14Id.AiBots => "ai_bots",
                UpdateFirewallConfigRequestVariant14Id.BotFilter => "bot_filter",
                UpdateFirewallConfigRequestVariant14Id.BotProtection => "bot_protection",
                UpdateFirewallConfigRequestVariant14Id.Owasp => "owasp",
                UpdateFirewallConfigRequestVariant14Id.TrafficSources => "traffic_sources",
                UpdateFirewallConfigRequestVariant14Id.VercelRuleset => "vercel_ruleset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant14Id? ToEnum(string value)
        {
            return value switch
            {
                "ai_bots" => UpdateFirewallConfigRequestVariant14Id.AiBots,
                "bot_filter" => UpdateFirewallConfigRequestVariant14Id.BotFilter,
                "bot_protection" => UpdateFirewallConfigRequestVariant14Id.BotProtection,
                "owasp" => UpdateFirewallConfigRequestVariant14Id.Owasp,
                "traffic_sources" => UpdateFirewallConfigRequestVariant14Id.TrafficSources,
                "vercel_ruleset" => UpdateFirewallConfigRequestVariant14Id.VercelRuleset,
                _ => null,
            };
        }
    }
}