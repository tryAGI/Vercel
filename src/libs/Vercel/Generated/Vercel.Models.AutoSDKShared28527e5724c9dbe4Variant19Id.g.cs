
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant19Id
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
    public static class AutoSDKShared28527e5724c9dbe4Variant19IdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant19Id value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant19Id.AiBots => "ai_bots",
                AutoSDKShared28527e5724c9dbe4Variant19Id.BotFilter => "bot_filter",
                AutoSDKShared28527e5724c9dbe4Variant19Id.BotProtection => "bot_protection",
                AutoSDKShared28527e5724c9dbe4Variant19Id.Owasp => "owasp",
                AutoSDKShared28527e5724c9dbe4Variant19Id.TrafficSources => "traffic_sources",
                AutoSDKShared28527e5724c9dbe4Variant19Id.VercelRuleset => "vercel_ruleset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant19Id? ToEnum(string value)
        {
            return value switch
            {
                "ai_bots" => AutoSDKShared28527e5724c9dbe4Variant19Id.AiBots,
                "bot_filter" => AutoSDKShared28527e5724c9dbe4Variant19Id.BotFilter,
                "bot_protection" => AutoSDKShared28527e5724c9dbe4Variant19Id.BotProtection,
                "owasp" => AutoSDKShared28527e5724c9dbe4Variant19Id.Owasp,
                "traffic_sources" => AutoSDKShared28527e5724c9dbe4Variant19Id.TrafficSources,
                "vercel_ruleset" => AutoSDKShared28527e5724c9dbe4Variant19Id.VercelRuleset,
                _ => null,
            };
        }
    }
}