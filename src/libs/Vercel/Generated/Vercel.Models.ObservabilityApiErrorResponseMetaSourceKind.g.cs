
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaSourceKind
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
    public static class ObservabilityApiErrorResponseMetaSourceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaSourceKind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaSourceKind.Aggregate => "aggregate",
                ObservabilityApiErrorResponseMetaSourceKind.Raw => "raw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaSourceKind? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => ObservabilityApiErrorResponseMetaSourceKind.Aggregate,
                "raw" => ObservabilityApiErrorResponseMetaSourceKind.Raw,
                _ => null,
            };
        }
    }
}