
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType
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
    public static class AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}