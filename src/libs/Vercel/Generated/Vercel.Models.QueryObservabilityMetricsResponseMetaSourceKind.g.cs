
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaSourceKind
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
    public static class QueryObservabilityMetricsResponseMetaSourceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaSourceKind value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaSourceKind.Aggregate => "aggregate",
                QueryObservabilityMetricsResponseMetaSourceKind.Raw => "raw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaSourceKind? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => QueryObservabilityMetricsResponseMetaSourceKind.Aggregate,
                "raw" => QueryObservabilityMetricsResponseMetaSourceKind.Raw,
                _ => null,
            };
        }
    }
}