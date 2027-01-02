
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        AuthorizationUnavailable,
        /// <summary>
        ///
        /// </summary>
        Forbidden,
        /// <summary>
        ///
        /// </summary>
        InternalError,
        /// <summary>
        ///
        /// </summary>
        InvalidRequest,
        /// <summary>
        ///
        /// </summary>
        IpAddressesHidden,
        /// <summary>
        ///
        /// </summary>
        PayloadTooLarge,
        /// <summary>
        ///
        /// </summary>
        PaymentRequired,
        /// <summary>
        ///
        /// </summary>
        QueryConcurrencyLimit,
        /// <summary>
        ///
        /// </summary>
        QueryFailed,
        /// <summary>
        ///
        /// </summary>
        QueryTimeout,
        /// <summary>
        ///
        /// </summary>
        RateLimited,
        /// <summary>
        ///
        /// </summary>
        ResultTooLarge,
        /// <summary>
        ///
        /// </summary>
        ServiceNotConfigured,
        /// <summary>
        ///
        /// </summary>
        ServiceUnavailable,
        /// <summary>
        ///
        /// </summary>
        Unauthorized,
        /// <summary>
        ///
        /// </summary>
        UnsupportedMediaType,
        /// <summary>
        ///
        /// </summary>
        UnsupportedQuery,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseErrorCode value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseErrorCode.AuthorizationUnavailable => "authorization_unavailable",
                ObservabilityApiErrorResponseErrorCode.Forbidden => "forbidden",
                ObservabilityApiErrorResponseErrorCode.InternalError => "internal_error",
                ObservabilityApiErrorResponseErrorCode.InvalidRequest => "invalid_request",
                ObservabilityApiErrorResponseErrorCode.IpAddressesHidden => "ip_addresses_hidden",
                ObservabilityApiErrorResponseErrorCode.PayloadTooLarge => "payload_too_large",
                ObservabilityApiErrorResponseErrorCode.PaymentRequired => "payment_required",
                ObservabilityApiErrorResponseErrorCode.QueryConcurrencyLimit => "query_concurrency_limit",
                ObservabilityApiErrorResponseErrorCode.QueryFailed => "query_failed",
                ObservabilityApiErrorResponseErrorCode.QueryTimeout => "query_timeout",
                ObservabilityApiErrorResponseErrorCode.RateLimited => "rate_limited",
                ObservabilityApiErrorResponseErrorCode.ResultTooLarge => "result_too_large",
                ObservabilityApiErrorResponseErrorCode.ServiceNotConfigured => "service_not_configured",
                ObservabilityApiErrorResponseErrorCode.ServiceUnavailable => "service_unavailable",
                ObservabilityApiErrorResponseErrorCode.Unauthorized => "unauthorized",
                ObservabilityApiErrorResponseErrorCode.UnsupportedMediaType => "unsupported_media_type",
                ObservabilityApiErrorResponseErrorCode.UnsupportedQuery => "unsupported_query",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "authorization_unavailable" => ObservabilityApiErrorResponseErrorCode.AuthorizationUnavailable,
                "forbidden" => ObservabilityApiErrorResponseErrorCode.Forbidden,
                "internal_error" => ObservabilityApiErrorResponseErrorCode.InternalError,
                "invalid_request" => ObservabilityApiErrorResponseErrorCode.InvalidRequest,
                "ip_addresses_hidden" => ObservabilityApiErrorResponseErrorCode.IpAddressesHidden,
                "payload_too_large" => ObservabilityApiErrorResponseErrorCode.PayloadTooLarge,
                "payment_required" => ObservabilityApiErrorResponseErrorCode.PaymentRequired,
                "query_concurrency_limit" => ObservabilityApiErrorResponseErrorCode.QueryConcurrencyLimit,
                "query_failed" => ObservabilityApiErrorResponseErrorCode.QueryFailed,
                "query_timeout" => ObservabilityApiErrorResponseErrorCode.QueryTimeout,
                "rate_limited" => ObservabilityApiErrorResponseErrorCode.RateLimited,
                "result_too_large" => ObservabilityApiErrorResponseErrorCode.ResultTooLarge,
                "service_not_configured" => ObservabilityApiErrorResponseErrorCode.ServiceNotConfigured,
                "service_unavailable" => ObservabilityApiErrorResponseErrorCode.ServiceUnavailable,
                "unauthorized" => ObservabilityApiErrorResponseErrorCode.Unauthorized,
                "unsupported_media_type" => ObservabilityApiErrorResponseErrorCode.UnsupportedMediaType,
                "unsupported_query" => ObservabilityApiErrorResponseErrorCode.UnsupportedQuery,
                _ => null,
            };
        }
    }
}