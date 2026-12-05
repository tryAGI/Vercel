
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType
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
    public static class AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}