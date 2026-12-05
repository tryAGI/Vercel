
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType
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
    public static class AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}