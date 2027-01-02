
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseErrorReason
    {
        /// <summary>
        ///
        /// </summary>
        ObservabilityPlusRequired,
        /// <summary>
        ///
        /// </summary>
        PriorityProjectRequired,
        /// <summary>
        ///
        /// </summary>
        QueryBytesLimit,
        /// <summary>
        ///
        /// </summary>
        RequestRateLimit,
        /// <summary>
        ///
        /// </summary>
        Timeout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseErrorReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseErrorReason value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseErrorReason.ObservabilityPlusRequired => "observability_plus_required",
                ObservabilityApiErrorResponseErrorReason.PriorityProjectRequired => "priority_project_required",
                ObservabilityApiErrorResponseErrorReason.QueryBytesLimit => "query_bytes_limit",
                ObservabilityApiErrorResponseErrorReason.RequestRateLimit => "request_rate_limit",
                ObservabilityApiErrorResponseErrorReason.Timeout => "timeout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseErrorReason? ToEnum(string value)
        {
            return value switch
            {
                "observability_plus_required" => ObservabilityApiErrorResponseErrorReason.ObservabilityPlusRequired,
                "priority_project_required" => ObservabilityApiErrorResponseErrorReason.PriorityProjectRequired,
                "query_bytes_limit" => ObservabilityApiErrorResponseErrorReason.QueryBytesLimit,
                "request_rate_limit" => ObservabilityApiErrorResponseErrorReason.RequestRateLimit,
                "timeout" => ObservabilityApiErrorResponseErrorReason.Timeout,
                _ => null,
            };
        }
    }
}