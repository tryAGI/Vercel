
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Converts a count or sum to a per-second rate. Incompatible with `normalize` and `calendarBucket`.
    /// </summary>
    public enum QueryObservabilityMetricsRequestMetricsVariant1Per
    {
        /// <summary>
        ///
        /// </summary>
        Second,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestMetricsVariant1PerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestMetricsVariant1Per value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestMetricsVariant1Per.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestMetricsVariant1Per? ToEnum(string value)
        {
            return value switch
            {
                "second" => QueryObservabilityMetricsRequestMetricsVariant1Per.Second,
                _ => null,
            };
        }
    }
}