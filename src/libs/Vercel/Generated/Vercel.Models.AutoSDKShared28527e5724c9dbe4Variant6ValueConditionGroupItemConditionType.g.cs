
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType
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
    public static class AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Environment => "environment",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Header => "header",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Host => "host",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Method => "method",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Path => "path",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Query => "query",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Region => "region",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Route => "route",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Header,
                "host" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Method,
                "path" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.TrafficSource,
                "user_agent" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}