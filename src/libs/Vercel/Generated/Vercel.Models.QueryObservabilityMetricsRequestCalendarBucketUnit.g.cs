
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Calendar unit that defines the bucket boundaries.
    /// </summary>
    public enum QueryObservabilityMetricsRequestCalendarBucketUnit
    {
        /// <summary>
        ///
        /// </summary>
        Day,
        /// <summary>
        ///
        /// </summary>
        Month,
        /// <summary>
        ///
        /// </summary>
        Week,
        /// <summary>
        ///
        /// </summary>
        Year,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricsRequestCalendarBucketUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricsRequestCalendarBucketUnit value)
        {
            return value switch
            {
                QueryObservabilityMetricsRequestCalendarBucketUnit.Day => "day",
                QueryObservabilityMetricsRequestCalendarBucketUnit.Month => "month",
                QueryObservabilityMetricsRequestCalendarBucketUnit.Week => "week",
                QueryObservabilityMetricsRequestCalendarBucketUnit.Year => "year",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricsRequestCalendarBucketUnit? ToEnum(string value)
        {
            return value switch
            {
                "day" => QueryObservabilityMetricsRequestCalendarBucketUnit.Day,
                "month" => QueryObservabilityMetricsRequestCalendarBucketUnit.Month,
                "week" => QueryObservabilityMetricsRequestCalendarBucketUnit.Week,
                "year" => QueryObservabilityMetricsRequestCalendarBucketUnit.Year,
                _ => null,
            };
        }
    }
}