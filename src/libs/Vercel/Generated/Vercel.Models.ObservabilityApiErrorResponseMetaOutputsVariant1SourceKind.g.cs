
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind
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
    public static class ObservabilityApiErrorResponseMetaOutputsVariant1SourceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind.Aggregate => "aggregate",
                ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind.Raw => "raw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind? ToEnum(string value)
        {
            return value switch
            {
                "aggregate" => ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind.Aggregate,
                "raw" => ObservabilityApiErrorResponseMetaOutputsVariant1SourceKind.Raw,
                _ => null,
            };
        }
    }
}