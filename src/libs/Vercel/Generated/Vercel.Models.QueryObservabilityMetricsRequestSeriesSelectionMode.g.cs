
#nullable enable

namespace Vercel
{
    /// <summary>
    /// How groups are selected. Exact ranking is the default. Approximate ranking uses less memory but may select different groups and cannot include a remainder.
    /// </summary>
    public enum QueryObservabilityMetricsRequestSeriesSelectionMode
    {
        /// <summary>
        ///
        /// </summary>
        Approximate,
        /// <summary>
        ///
        /// </summary>
        Exact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestSeriesSelectionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestSeriesSelectionMode value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestSeriesSelectionMode.Approximate => "approximate",
                QueryObservabilityMetricsRequestSeriesSelectionMode.Exact => "exact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestSeriesSelectionMode? ToEnum(string value)
        {
            return value switch
            {
                "approximate" => QueryObservabilityMetricsRequestSeriesSelectionMode.Approximate,
                "exact" => QueryObservabilityMetricsRequestSeriesSelectionMode.Exact,
                _ => null,
            };
        }
    }
}