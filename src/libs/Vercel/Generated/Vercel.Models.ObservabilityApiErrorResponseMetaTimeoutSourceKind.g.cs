
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaTimeoutSourceKind
    {
        /// <summary>
        ///
        /// </summary>
        Aggregate,
        /// <summary>
        ///
        /// </summary>
        Raw,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaTimeoutSourceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaTimeoutSourceKind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaTimeoutSourceKind.Aggregate => "aggregate",
                ObservabilityApiErrorResponseMetaTimeoutSourceKind.Raw => "raw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaTimeoutSourceKind? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => ObservabilityApiErrorResponseMetaTimeoutSourceKind.Aggregate,
                "raw" => ObservabilityApiErrorResponseMetaTimeoutSourceKind.Raw,
                _ => null,
            };
        }
    }
}