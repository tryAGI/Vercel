
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryObservabilityMetricsResponseMetaOutputsVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Formula,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsResponseMetaOutputsVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsResponseMetaOutputsVariant2Kind value)
        {
            return value switch
            {
                QueryObservabilityMetricsResponseMetaOutputsVariant2Kind.Formula => "formula",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsResponseMetaOutputsVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "formula" => QueryObservabilityMetricsResponseMetaOutputsVariant2Kind.Formula,
                _ => null,
            };
        }
    }
}