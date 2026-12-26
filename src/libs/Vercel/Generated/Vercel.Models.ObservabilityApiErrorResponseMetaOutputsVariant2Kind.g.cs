
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Formula,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaOutputsVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant2Kind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant2Kind.Formula => "formula",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "formula" => ObservabilityApiErrorResponseMetaOutputsVariant2Kind.Formula,
                _ => null,
            };
        }
    }
}