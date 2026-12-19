
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType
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
    public static class AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotCategory => "bot_category",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotName => "bot_name",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotProtection => "bot_protection",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotStatus => "bot_status",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Cookie => "cookie",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.DomainEnvironment => "domain_environment",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Environment => "environment",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoAsNumber => "geo_as_number",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCity => "geo_city",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoContinent => "geo_continent",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCountry => "geo_country",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCountryRegion => "geo_country_region",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Header => "header",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Host => "host",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.IpAddress => "ip_address",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ja3Digest => "ja3_digest",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ja4Digest => "ja4_digest",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Method => "method",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Path => "path",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Protocol => "protocol",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Query => "query",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.RateLimitApiId => "rate_limit_api_id",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.RawPath => "raw_path",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Region => "region",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ResponseCode => "response_code",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ResponseHeader => "response_header",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Route => "route",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ruleset => "ruleset",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Scheme => "scheme",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ServerAction => "server_action",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.SharedCondition => "shared_condition",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TargetPath => "target_path",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TrafficSource => "traffic_source",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TrustedSource => "trusted_source",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.UserAgent => "user_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType? ToEnum(string value)
        {
            return value switch
            {
                "bot_category" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotCategory,
                "bot_name" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotName,
                "bot_protection" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotProtection,
                "bot_status" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.BotStatus,
                "cookie" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Cookie,
                "domain_environment" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.DomainEnvironment,
                "environment" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Environment,
                "geo_as_number" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoAsNumber,
                "geo_city" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCity,
                "geo_continent" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoContinent,
                "geo_country" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCountry,
                "geo_country_region" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.GeoCountryRegion,
                "header" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Header,
                "host" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Host,
                "ip_address" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.IpAddress,
                "ja3_digest" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ja3Digest,
                "ja4_digest" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ja4Digest,
                "method" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Method,
                "path" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Path,
                "protocol" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Protocol,
                "query" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Query,
                "rate_limit_api_id" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.RateLimitApiId,
                "raw_path" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.RawPath,
                "region" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Region,
                "response_code" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ResponseCode,
                "response_header" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ResponseHeader,
                "route" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Route,
                "ruleset" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Ruleset,
                "scheme" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.Scheme,
                "server_action" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.ServerAction,
                "shared_condition" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.SharedCondition,
                "target_path" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TargetPath,
                "traffic_source" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TrafficSource,
                "trusted_source" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.TrustedSource,
                "user_agent" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionType.UserAgent,
                _ => null,
            };
        }
    }
}