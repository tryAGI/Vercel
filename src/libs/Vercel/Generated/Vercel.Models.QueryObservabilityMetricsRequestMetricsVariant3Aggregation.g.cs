
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Counts distinct tuples (`unique`) or tuples seen exactly once (`singleton`, only on supported Web Analytics metrics).
    /// </summary>
    public enum QueryObservabilityMetricsRequestMetricsVariant3Aggregation
    {
        /// <summary>
        ///
        /// </summary>
        Singleton,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestMetricsVariant3AggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestMetricsVariant3Aggregation value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestMetricsVariant3Aggregation.Singleton => "singleton",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestMetricsVariant3Aggregation? ToEnum(string value)
        {
            return value switch
            {
                "singleton" => QueryObservabilityMetricsRequestMetricsVariant3Aggregation.Singleton,
                _ => null,
            };
        }
    }
}