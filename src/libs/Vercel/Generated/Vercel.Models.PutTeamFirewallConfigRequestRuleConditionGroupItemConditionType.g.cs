
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType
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
    public static class PutTeamFirewallConfigRequestRuleConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotCategory => "bot_category",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotName => "bot_name",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotProtection => "bot_protection",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotStatus => "bot_status",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Cookie => "cookie",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Environment => "environment",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCity => "geo_city",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoContinent => "geo_continent",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCountry => "geo_country",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Header => "header",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Host => "host",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.IpAddress => "ip_address",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Method => "method",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Path => "path",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Protocol => "protocol",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Query => "query",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.RawPath => "raw_path",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Region => "region",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ResponseCode => "response_code",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ResponseHeader => "response_header",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Route => "route",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ruleset => "ruleset",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Scheme => "scheme",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ServerAction => "server_action",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.SharedCondition => "shared_condition",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.TargetPath => "target_path",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.TrafficSource => "traffic_source",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotCategory,
                "bot_name" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotName,
                "bot_protection" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotProtection,
                "bot_status" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.BotStatus,
                "cookie" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Cookie,
                "domain_environment" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.DomainEnvironment,
                "environment" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Environment,
                "geo_as_number" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCity,
                "geo_continent" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoContinent,
                "geo_country" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.GeoCountryRegion,
                "header" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Header,
                "host" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Host,
                "ip_address" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ja4Digest,
                "method" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Method,
                "path" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Path,
                "protocol" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Protocol,
                "query" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.RawPath,
                "region" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Region,
                "response_code" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ResponseCode,
                "response_header" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ResponseHeader,
                "route" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Route,
                "ruleset" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Ruleset,
                "scheme" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.Scheme,
                "server_action" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.ServerAction,
                "shared_condition" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.SharedCondition,
                "target_path" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.TargetPath,
                "traffic_source" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.TrafficSource,
                "user_agent" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}