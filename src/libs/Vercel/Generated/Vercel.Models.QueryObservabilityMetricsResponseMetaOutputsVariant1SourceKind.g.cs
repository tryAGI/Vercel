
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind
    {
        /// <summary>
        ///
        /// </summary>
        Aggregate,
        /// <summary>
        ///
        /// </summary>
        Raw,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind.Aggregate => "aggregate",
                QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind.Raw => "raw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind.Aggregate,
                "raw" => QueryObservabilityMetricsResponseMetaOutputsVariant1SourceKind.Raw,
                _ => null,
            };
        }
    }
}