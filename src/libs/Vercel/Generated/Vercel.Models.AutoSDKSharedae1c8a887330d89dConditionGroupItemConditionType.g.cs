
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType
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
    public static class AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Environment => "environment",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Header => "header",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Host => "host",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Method => "method",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Path => "path",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Query => "query",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Region => "region",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Route => "route",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Header,
                "host" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Method,
                "path" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.TrafficSource,
                "user_agent" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}