
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Metric,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaOutputsVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant1Kind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant1Kind.Metric => "metric",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "metric" => ObservabilityApiErrorResponseMetaOutputsVariant1Kind.Metric,
                _ => null,
            };
        }
    }
}