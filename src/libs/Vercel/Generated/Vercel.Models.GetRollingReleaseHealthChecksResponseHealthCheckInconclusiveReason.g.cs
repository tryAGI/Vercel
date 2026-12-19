
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Why the run was inconclusive<br/>
    /// Example: NO_TRAFFIC
    /// </summary>
    public enum GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason
    {
        /// <summary>
        ///
        /// </summary>
        InvalidCounts,
        /// <summary>
        ///
        /// </summary>
        MetricsUnavailable,
        /// <summary>
        ///
        /// </summary>
        NoTraffic,
        /// <summary>
        ///
        /// </summary>
        PipelineLagging,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason value)
        {
            return value switch
            {
                GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.InvalidCounts => "INVALID_COUNTS",
                GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.MetricsUnavailable => "METRICS_UNAVAILABLE",
                GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.NoTraffic => "NO_TRAFFIC",
                GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.PipelineLagging => "PIPELINE_LAGGING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason? ToEnum(string value)
        {
            return value switch
            {
                "INVALID_COUNTS" => GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.InvalidCounts,
                "METRICS_UNAVAILABLE" => GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.MetricsUnavailable,
                "NO_TRAFFIC" => GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.NoTraffic,
                "PIPELINE_LAGGING" => GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason.PipelineLagging,
                _ => null,
            };
        }
    }
}