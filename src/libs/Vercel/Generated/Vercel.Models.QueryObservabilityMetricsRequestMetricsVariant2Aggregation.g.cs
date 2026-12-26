
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Counts distinct tuples (`unique`) or tuples seen exactly once (`singleton`, only on supported Web Analytics metrics).
    /// </summary>
    public enum QueryObservabilityMetricsRequestMetricsVariant2Aggregation
    {
        /// <summary>
        ///
        /// </summary>
        Unique,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestMetricsVariant2AggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestMetricsVariant2Aggregation value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestMetricsVariant2Aggregation.Unique => "unique",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestMetricsVariant2Aggregation? ToEnum(string value)
        {
            return value switch
            {
                "unique" => QueryObservabilityMetricsRequestMetricsVariant2Aggregation.Unique,
                _ => null,
            };
        }
    }
}