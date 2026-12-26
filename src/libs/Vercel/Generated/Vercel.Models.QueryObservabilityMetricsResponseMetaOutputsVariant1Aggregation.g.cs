
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation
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
        Singleton,
        /// <summary>
        ///
        /// </summary>
        Stddev,
        /// <summary>
        ///
        /// </summary>
        Sum,
        /// <summary>
        ///
        /// </summary>
        Unique,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant1AggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Avg => "avg",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Count => "count",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Max => "max",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Min => "min",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P50 => "p50",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P75 => "p75",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P90 => "p90",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P95 => "p95",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P99 => "p99",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Singleton => "singleton",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Stddev => "stddev",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Sum => "sum",
                QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Unique => "unique",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation? ToEnum(string value)
        {
            return value switch
            {
                "avg" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Avg,
                "count" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Count,
                "max" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Max,
                "min" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Min,
                "p50" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P50,
                "p75" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P75,
                "p90" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P90,
                "p95" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P95,
                "p99" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.P99,
                "singleton" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Singleton,
                "stddev" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Stddev,
                "sum" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Sum,
                "unique" => QueryObservabilityMetricsResponseMetaOutputsVariant1Aggregation.Unique,
                _ => null,
            };
        }
    }
}