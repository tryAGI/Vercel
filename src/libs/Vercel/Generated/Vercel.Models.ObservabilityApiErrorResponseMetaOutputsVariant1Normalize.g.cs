
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant1Normalize
    {
        /// <summary>
        ///
        /// </summary>
        Percent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaOutputsVariant1NormalizeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant1Normalize value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant1Normalize.Percent => "percent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant1Normalize? ToEnum(string value)
        {
            return value switch
            {
                "percent" => ObservabilityApiErrorResponseMetaOutputsVariant1Normalize.Percent,
                _ => null,
            };
        }
    }
}