
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Ascending or descending order of the summary values.
    /// </summary>
    public enum QueryObservabilityMetricsRequestOrderByItemDirection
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
    public static class QueryObservabilityMetricsRequestOrderByItemDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestOrderByItemDirection value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestOrderByItemDirection.Asc => "asc",
                QueryObservabilityMetricsRequestOrderByItemDirection.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestOrderByItemDirection? ToEnum(string value)
        {
            return value switch
            {
                "asc" => QueryObservabilityMetricsRequestOrderByItemDirection.Asc,
                "desc" => QueryObservabilityMetricsRequestOrderByItemDirection.Desc,
                _ => null,
            };
        }
    }
}