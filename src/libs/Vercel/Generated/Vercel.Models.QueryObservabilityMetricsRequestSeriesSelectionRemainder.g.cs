
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Combines unselected groups into one additional group marked `isRemainder`. Required for selection without a bucket.
    /// </summary>
    public enum QueryObservabilityMetricsRequestSeriesSelectionRemainder
    {
        /// <summary>
        ///
        /// </summary>
        Aggregate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestSeriesSelectionRemainderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestSeriesSelectionRemainder value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestSeriesSelectionRemainder.Aggregate => "aggregate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestSeriesSelectionRemainder? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => QueryObservabilityMetricsRequestSeriesSelectionRemainder.Aggregate,
                _ => null,
            };
        }
    }
}