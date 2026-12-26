
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Expresses each group as a percentage of the total, separately for each time bucket. Available for count or sum without `per`.
    /// </summary>
    public enum QueryObservabilityMetricsRequestMetricsVariant1Normalize
    {
        /// <summary>
        ///
        /// </summary>
        Percent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestMetricsVariant1NormalizeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestMetricsVariant1Normalize value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestMetricsVariant1Normalize.Percent => "percent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestMetricsVariant1Normalize? ToEnum(string value)
        {
            return value switch
            {
                "percent" => QueryObservabilityMetricsRequestMetricsVariant1Normalize.Percent,
                _ => null,
            };
        }
    }
}