
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Display unit for the metric.
    /// </summary>
    public enum GetObservabilityMetricMetadataResponseMetadataUnit
    {
        /// <summary>
        ///
        /// </summary>
        Bytes,
        /// <summary>
        ///
        /// </summary>
        Count,
        /// <summary>
        ///
        /// </summary>
        Days,
        /// <summary>
        ///
        /// </summary>
        GigabyteHour,
        /// <summary>
        ///
        /// </summary>
        Gigabytes,
        /// <summary>
        ///
        /// </summary>
        Hours,
        /// <summary>
        ///
        /// </summary>
        Kilobytes,
        /// <summary>
        ///
        /// </summary>
        Megabytes,
        /// <summary>
        ///
        /// </summary>
        Microseconds,
        /// <summary>
        ///
        /// </summary>
        Milliseconds,
        /// <summary>
        ///
        /// </summary>
        Minutes,
        /// <summary>
        ///
        /// </summary>
        Nanoseconds,
        /// <summary>
        ///
        /// </summary>
        Percent,
        /// <summary>
        ///
        /// </summary>
        Petabytes,
        /// <summary>
        ///
        /// </summary>
        Seconds,
        /// <summary>
        ///
        /// </summary>
        Terabytes,
        /// <summary>
        ///
        /// </summary>
        Units,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetObservabilityMetricMetadataResponseMetadataUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetObservabilityMetricMetadataResponseMetadataUnit value)
        {
            return value switch
            {
                GetObservabilityMetricMetadataResponseMetadataUnit.Bytes => "bytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Count => "count",
                GetObservabilityMetricMetadataResponseMetadataUnit.Days => "days",
                GetObservabilityMetricMetadataResponseMetadataUnit.GigabyteHour => "gigabyte_hour",
                GetObservabilityMetricMetadataResponseMetadataUnit.Gigabytes => "gigabytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Hours => "hours",
                GetObservabilityMetricMetadataResponseMetadataUnit.Kilobytes => "kilobytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Megabytes => "megabytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Microseconds => "microseconds",
                GetObservabilityMetricMetadataResponseMetadataUnit.Milliseconds => "milliseconds",
                GetObservabilityMetricMetadataResponseMetadataUnit.Minutes => "minutes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Nanoseconds => "nanoseconds",
                GetObservabilityMetricMetadataResponseMetadataUnit.Percent => "percent",
                GetObservabilityMetricMetadataResponseMetadataUnit.Petabytes => "petabytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Seconds => "seconds",
                GetObservabilityMetricMetadataResponseMetadataUnit.Terabytes => "terabytes",
                GetObservabilityMetricMetadataResponseMetadataUnit.Units => "units",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetObservabilityMetricMetadataResponseMetadataUnit? ToEnum(string value)
        {
            return value switch
            {
                "bytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Bytes,
                "count" => GetObservabilityMetricMetadataResponseMetadataUnit.Count,
                "days" => GetObservabilityMetricMetadataResponseMetadataUnit.Days,
                "gigabyte_hour" => GetObservabilityMetricMetadataResponseMetadataUnit.GigabyteHour,
                "gigabytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Gigabytes,
                "hours" => GetObservabilityMetricMetadataResponseMetadataUnit.Hours,
                "kilobytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Kilobytes,
                "megabytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Megabytes,
                "microseconds" => GetObservabilityMetricMetadataResponseMetadataUnit.Microseconds,
                "milliseconds" => GetObservabilityMetricMetadataResponseMetadataUnit.Milliseconds,
                "minutes" => GetObservabilityMetricMetadataResponseMetadataUnit.Minutes,
                "nanoseconds" => GetObservabilityMetricMetadataResponseMetadataUnit.Nanoseconds,
                "percent" => GetObservabilityMetricMetadataResponseMetadataUnit.Percent,
                "petabytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Petabytes,
                "seconds" => GetObservabilityMetricMetadataResponseMetadataUnit.Seconds,
                "terabytes" => GetObservabilityMetricMetadataResponseMetadataUnit.Terabytes,
                "units" => GetObservabilityMetricMetadataResponseMetadataUnit.Units,
                _ => null,
            };
        }
    }
}