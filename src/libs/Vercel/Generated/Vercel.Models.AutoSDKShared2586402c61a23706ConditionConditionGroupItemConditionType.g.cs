
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType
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
    public static class AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}