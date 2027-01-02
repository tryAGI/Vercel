
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType
    {
        /// <summary>
        ///
        /// </summary>
        BotCategory,
        /// <summary>
        ///
        /// </summary>
        BotName,
        /// <summary>
        ///
        /// </summary>
        BotProtection,
        /// <summary>
        ///
        /// </summary>
        BotStatus,
        /// <summary>
        ///
        /// </summary>
        Cookie,
        /// <summary>
        ///
        /// </summary>
        DomainEnvironment,
        /// <summary>
        ///
        /// </summary>
        Environment,
        /// <summary>
        ///
        /// </summary>
        GeoAsNumber,
        /// <summary>
        ///
        /// </summary>
        GeoCity,
        /// <summary>
        ///
        /// </summary>
        GeoContinent,
        /// <summary>
        ///
        /// </summary>
        GeoCountry,
        /// <summary>
        ///
        /// </summary>
        GeoCountryRegion,
        /// <summary>
        ///
        /// </summary>
        Header,
        /// <summary>
        ///
        /// </summary>
        Host,
        /// <summary>
        ///
        /// </summary>
        IpAddress,
        /// <summary>
        ///
        /// </summary>
        Ja3Digest,
        /// <summary>
        ///
        /// </summary>
        Ja4Digest,
        /// <summary>
        ///
        /// </summary>
        Method,
        /// <summary>
        ///
        /// </summary>
        Path,
        /// <summary>
        ///
        /// </summary>
        Protocol,
        /// <summary>
        ///
        /// </summary>
        Query,
        /// <summary>
        ///
        /// </summary>
        RateLimitApiId,
        /// <summary>
        ///
        /// </summary>
        RawPath,
        /// <summary>
        ///
        /// </summary>
        Region,
        /// <summary>
        ///
        /// </summary>
        ResponseCode,
        /// <summary>
        ///
        /// </summary>
        ResponseHeader,
        /// <summary>
        ///
        /// </summary>
        Route,
        /// <summary>
        ///
        /// </summary>
        Ruleset,
        /// <summary>
        ///
        /// </summary>
        Scheme,
        /// <summary>
        ///
        /// </summary>
        ServerAction,
        /// <summary>
        ///
        /// </summary>
        SharedCondition,
        /// <summary>
        ///
        /// </summary>
        TargetPath,
        /// <summary>
        ///
        /// </summary>
        TrafficSource,
        /// <summary>
        ///
        /// </summary>
        UserAgent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotCategory => "bot_category",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotName => "bot_name",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotProtection => "bot_protection",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotStatus => "bot_status",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Cookie => "cookie",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Environment => "environment",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCity => "geo_city",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoContinent => "geo_continent",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCountry => "geo_country",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Header => "header",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Host => "host",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.IpAddress => "ip_address",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Method => "method",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Path => "path",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Protocol => "protocol",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Query => "query",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.RawPath => "raw_path",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Region => "region",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ResponseCode => "response_code",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ResponseHeader => "response_header",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Route => "route",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ruleset => "ruleset",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Scheme => "scheme",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ServerAction => "server_action",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.SharedCondition => "shared_condition",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.TargetPath => "target_path",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.TrafficSource => "traffic_source",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotCategory,
                "bot_name" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotName,
                "bot_protection" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotProtection,
                "bot_status" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.BotStatus,
                "cookie" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Cookie,
                "domain_environment" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.DomainEnvironment,
                "environment" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Environment,
                "geo_as_number" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCity,
                "geo_continent" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoContinent,
                "geo_country" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.GeoCountryRegion,
                "header" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Header,
                "host" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Host,
                "ip_address" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ja4Digest,
                "method" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Method,
                "path" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Path,
                "protocol" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Protocol,
                "query" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.RawPath,
                "region" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Region,
                "response_code" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ResponseCode,
                "response_header" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ResponseHeader,
                "route" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Route,
                "ruleset" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Ruleset,
                "scheme" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.Scheme,
                "server_action" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.ServerAction,
                "shared_condition" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.SharedCondition,
                "target_path" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.TargetPath,
                "traffic_source" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.TrafficSource,
                "user_agent" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}