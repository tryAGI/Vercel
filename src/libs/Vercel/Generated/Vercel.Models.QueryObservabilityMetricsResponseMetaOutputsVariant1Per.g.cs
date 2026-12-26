
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant1Per
    {
        /// <summary>
        ///
        /// </summary>
        Second,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant1PerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant1Per value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant1Per.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant1Per? ToEnum(string value)
        {
            return value switch
            {
                "second" => QueryObservabilityMetricsResponseMetaOutputsVariant1Per.Second,
                _ => null,
            };
        }
    }
}