
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation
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
    public static class ObservabilityApiErrorResponseMetaOutputsVariant1AggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Avg => "avg",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Count => "count",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Max => "max",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Min => "min",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P50 => "p50",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P75 => "p75",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P90 => "p90",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P95 => "p95",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P99 => "p99",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Singleton => "singleton",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Stddev => "stddev",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Sum => "sum",
                ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Unique => "unique",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation? ToEnum(string value)
        {
            return value switch
            {
                "avg" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Avg,
                "count" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Count,
                "max" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Max,
                "min" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Min,
                "p50" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P50,
                "p75" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P75,
                "p90" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P90,
                "p95" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P95,
                "p99" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.P99,
                "singleton" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Singleton,
                "stddev" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Stddev,
                "sum" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Sum,
                "unique" => ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation.Unique,
                _ => null,
            };
        }
    }
}