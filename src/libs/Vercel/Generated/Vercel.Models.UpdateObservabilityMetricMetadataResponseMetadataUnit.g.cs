
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Display unit for the metric.
    /// </summary>
    public enum UpdateObservabilityMetricMetadataResponseMetadataUnit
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
    public static class UpdateObservabilityMetricMetadataResponseMetadataUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateObservabilityMetricMetadataResponseMetadataUnit value)
        {
            return value switch
            {
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Bytes => "bytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Count => "count",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Days => "days",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.GigabyteHour => "gigabyte_hour",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Gigabytes => "gigabytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Hours => "hours",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Kilobytes => "kilobytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Megabytes => "megabytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Microseconds => "microseconds",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Milliseconds => "milliseconds",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Minutes => "minutes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Nanoseconds => "nanoseconds",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Percent => "percent",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Petabytes => "petabytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Seconds => "seconds",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Terabytes => "terabytes",
                UpdateObservabilityMetricMetadataResponseMetadataUnit.Units => "units",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateObservabilityMetricMetadataResponseMetadataUnit? ToEnum(string value)
        {
            return value switch
            {
                "bytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Bytes,
                "count" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Count,
                "days" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Days,
                "gigabyte_hour" => UpdateObservabilityMetricMetadataResponseMetadataUnit.GigabyteHour,
                "gigabytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Gigabytes,
                "hours" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Hours,
                "kilobytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Kilobytes,
                "megabytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Megabytes,
                "microseconds" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Microseconds,
                "milliseconds" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Milliseconds,
                "minutes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Minutes,
                "nanoseconds" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Nanoseconds,
                "percent" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Percent,
                "petabytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Petabytes,
                "seconds" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Seconds,
                "terabytes" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Terabytes,
                "units" => UpdateObservabilityMetricMetadataResponseMetadataUnit.Units,
                _ => null,
            };
        }
    }
}