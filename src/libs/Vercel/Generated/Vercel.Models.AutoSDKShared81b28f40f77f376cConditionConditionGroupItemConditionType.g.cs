
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType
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
        TrustedSource,
        /// <summary>
        ///
        /// </summary>
        UserAgent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}