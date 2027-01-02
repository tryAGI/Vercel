
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Whether Vercel provides the metric or the team reports it.
    /// </summary>
    public enum ListObservabilityMetricsResponseMetricKind
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        System,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListObservabilityMetricsResponseMetricKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListObservabilityMetricsResponseMetricKind value)
        {
            return value switch
            {
                ListObservabilityMetricsResponseMetricKind.Custom => "custom",
                ListObservabilityMetricsResponseMetricKind.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListObservabilityMetricsResponseMetricKind? ToEnum(string value)
        {
            return value switch
            {
                "custom" => ListObservabilityMetricsResponseMetricKind.Custom,
                "system" => ListObservabilityMetricsResponseMetricKind.System,
                _ => null,
            };
        }
    }
}