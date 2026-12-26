
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Default Value: all<br/>
    /// Example: system
    /// </summary>
    public enum ListObservabilityMetricsKind
    {
        /// <summary>
        ///
        /// </summary>
        All,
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
    public static class ListObservabilityMetricsKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListObservabilityMetricsKind value)
        {
            return value switch
            {
                ListObservabilityMetricsKind.All => "all",
                ListObservabilityMetricsKind.Custom => "custom",
                ListObservabilityMetricsKind.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListObservabilityMetricsKind? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListObservabilityMetricsKind.All,
                "custom" => ListObservabilityMetricsKind.Custom,
                "system" => ListObservabilityMetricsKind.System,
                _ => null,
            };
        }
    }
}