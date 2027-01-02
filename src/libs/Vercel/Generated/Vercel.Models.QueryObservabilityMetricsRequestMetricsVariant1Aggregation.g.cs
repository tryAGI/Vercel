
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Calculation applied to the matching observations. Supported aggregations depend on the metric. For built-in `vercel.*.count` metrics, use `count`, not `sum` (`count` returns the total). For `*_count` and numeric measure metrics, `count` counts rows and `sum` sums values.
    /// </summary>
    public enum QueryObservabilityMetricsRequestMetricsVariant1Aggregation
    {
        /// <summary>
        ///
        /// </summary>
        Avg,
        /// <summary>
        ///
        /// </summary>
        Count,
        /// <summary>
        ///
        /// </summary>
        Max,
        /// <summary>
        ///
        /// </summary>
        Min,
        /// <summary>
        ///
        /// </summary>
        P50,
        /// <summary>
        ///
        /// </summary>
        P75,
        /// <summary>
        ///
        /// </summary>
        P90,
        /// <summary>
        ///
        /// </summary>
        P95,
        /// <summary>
        ///
        /// </summary>
        P99,
        /// <summary>
        ///
        /// </summary>
        Stddev,
        /// <summary>
        ///
        /// </summary>
        Sum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestMetricsVariant1AggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestMetricsVariant1Aggregation value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Avg => "avg",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Count => "count",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Max => "max",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Min => "min",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P50 => "p50",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P75 => "p75",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P90 => "p90",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P95 => "p95",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P99 => "p99",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Stddev => "stddev",
                QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Sum => "sum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestMetricsVariant1Aggregation? ToEnum(string value)
        {
            return value switch
            {
                "avg" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Avg,
                "count" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Count,
                "max" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Max,
                "min" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Min,
                "p50" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P50,
                "p75" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P75,
                "p90" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P90,
                "p95" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P95,
                "p99" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.P99,
                "stddev" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Stddev,
                "sum" => QueryObservabilityMetricsRequestMetricsVariant1Aggregation.Sum,
                _ => null,
            };
        }
    }
}