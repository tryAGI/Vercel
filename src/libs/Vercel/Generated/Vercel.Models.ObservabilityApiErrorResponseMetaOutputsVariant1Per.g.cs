
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaOutputsVariant1Per
    {
        /// <summary>
        ///
        /// </summary>
        Second,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaOutputsVariant1PerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaOutputsVariant1Per value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaOutputsVariant1Per.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaOutputsVariant1Per? ToEnum(string value)
        {
            return value switch
            {
                "second" => ObservabilityApiErrorResponseMetaOutputsVariant1Per.Second,
                _ => null,
            };
        }
    }
}