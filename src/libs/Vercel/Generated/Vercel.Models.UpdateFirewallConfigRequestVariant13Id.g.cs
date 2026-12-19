
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant13Id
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
    public static class UpdateFirewallConfigRequestVariant13IdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant13Id value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant13Id.AiBots => "ai_bots",
                UpdateFirewallConfigRequestVariant13Id.BotFilter => "bot_filter",
                UpdateFirewallConfigRequestVariant13Id.BotProtection => "bot_protection",
                UpdateFirewallConfigRequestVariant13Id.Owasp => "owasp",
                UpdateFirewallConfigRequestVariant13Id.TrafficSources => "traffic_sources",
                UpdateFirewallConfigRequestVariant13Id.VercelRuleset => "vercel_ruleset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant13Id? ToEnum(string value)
        {
            return value switch
            {
                "ai_bots" => UpdateFirewallConfigRequestVariant13Id.AiBots,
                "bot_filter" => UpdateFirewallConfigRequestVariant13Id.BotFilter,
                "bot_protection" => UpdateFirewallConfigRequestVariant13Id.BotProtection,
                "owasp" => UpdateFirewallConfigRequestVariant13Id.Owasp,
                "traffic_sources" => UpdateFirewallConfigRequestVariant13Id.TrafficSources,
                "vercel_ruleset" => UpdateFirewallConfigRequestVariant13Id.VercelRuleset,
                _ => null,
            };
        }
    }
}