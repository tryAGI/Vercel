
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType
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
    public static class AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Environment => "environment",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Header => "header",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Host => "host",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Method => "method",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Path => "path",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Query => "query",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Region => "region",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Route => "route",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Header,
                "host" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Method,
                "path" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.TrafficSource,
                "user_agent" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}