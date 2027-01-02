
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant1Normalize
    {
        /// <summary>
        ///
        /// </summary>
        Percent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant1NormalizeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant1Normalize value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant1Normalize.Percent => "percent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant1Normalize? ToEnum(string value)
        {
            return value switch
            {
                "percent" => QueryObservabilityMetricsResponseMetaOutputsVariant1Normalize.Percent,
                _ => null,
            };
        }
    }
}