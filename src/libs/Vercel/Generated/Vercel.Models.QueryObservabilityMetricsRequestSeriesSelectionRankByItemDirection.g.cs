
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Descending selects the largest values first. Ascending selects the smallest.
    /// </summary>
    public enum QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection.Asc => "asc",
                QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection? ToEnum(string value)
        {
            return value switch
            {
                "asc" => QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection.Asc,
                "desc" => QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection.Desc,
                _ => null,
            };
        }
    }
}