
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Unit used to display metric values. Changing the unit does not convert existing observations.
    /// </summary>
    public enum UpdateObservabilityMetricMetadataRequestUnit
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
    public static class UpdateObservabilityMetricMetadataRequestUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateObservabilityMetricMetadataRequestUnit value)
        {
            return value switch
            {
                UpdateObservabilityMetricMetadataRequestUnit.Bytes => "bytes",
                UpdateObservabilityMetricMetadataRequestUnit.Count => "count",
                UpdateObservabilityMetricMetadataRequestUnit.Days => "days",
                UpdateObservabilityMetricMetadataRequestUnit.GigabyteHour => "gigabyte_hour",
                UpdateObservabilityMetricMetadataRequestUnit.Gigabytes => "gigabytes",
                UpdateObservabilityMetricMetadataRequestUnit.Hours => "hours",
                UpdateObservabilityMetricMetadataRequestUnit.Kilobytes => "kilobytes",
                UpdateObservabilityMetricMetadataRequestUnit.Megabytes => "megabytes",
                UpdateObservabilityMetricMetadataRequestUnit.Microseconds => "microseconds",
                UpdateObservabilityMetricMetadataRequestUnit.Milliseconds => "milliseconds",
                UpdateObservabilityMetricMetadataRequestUnit.Minutes => "minutes",
                UpdateObservabilityMetricMetadataRequestUnit.Nanoseconds => "nanoseconds",
                UpdateObservabilityMetricMetadataRequestUnit.Percent => "percent",
                UpdateObservabilityMetricMetadataRequestUnit.Petabytes => "petabytes",
                UpdateObservabilityMetricMetadataRequestUnit.Seconds => "seconds",
                UpdateObservabilityMetricMetadataRequestUnit.Terabytes => "terabytes",
                UpdateObservabilityMetricMetadataRequestUnit.Units => "units",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateObservabilityMetricMetadataRequestUnit? ToEnum(string value)
        {
            return value switch
            {
                "bytes" => UpdateObservabilityMetricMetadataRequestUnit.Bytes,
                "count" => UpdateObservabilityMetricMetadataRequestUnit.Count,
                "days" => UpdateObservabilityMetricMetadataRequestUnit.Days,
                "gigabyte_hour" => UpdateObservabilityMetricMetadataRequestUnit.GigabyteHour,
                "gigabytes" => UpdateObservabilityMetricMetadataRequestUnit.Gigabytes,
                "hours" => UpdateObservabilityMetricMetadataRequestUnit.Hours,
                "kilobytes" => UpdateObservabilityMetricMetadataRequestUnit.Kilobytes,
                "megabytes" => UpdateObservabilityMetricMetadataRequestUnit.Megabytes,
                "microseconds" => UpdateObservabilityMetricMetadataRequestUnit.Microseconds,
                "milliseconds" => UpdateObservabilityMetricMetadataRequestUnit.Milliseconds,
                "minutes" => UpdateObservabilityMetricMetadataRequestUnit.Minutes,
                "nanoseconds" => UpdateObservabilityMetricMetadataRequestUnit.Nanoseconds,
                "percent" => UpdateObservabilityMetricMetadataRequestUnit.Percent,
                "petabytes" => UpdateObservabilityMetricMetadataRequestUnit.Petabytes,
                "seconds" => UpdateObservabilityMetricMetadataRequestUnit.Seconds,
                "terabytes" => UpdateObservabilityMetricMetadataRequestUnit.Terabytes,
                "units" => UpdateObservabilityMetricMetadataRequestUnit.Units,
                _ => null,
            };
        }
    }
}