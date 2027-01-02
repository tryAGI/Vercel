
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Metric,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant1Kind value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant1Kind.Metric => "metric",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "metric" => QueryObservabilityMetricsResponseMetaOutputsVariant1Kind.Metric,
                _ => null,
            };
        }
    }
}