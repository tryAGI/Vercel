
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ObservabilityApiErrorResponseMetaTimeoutResultKind
    {
        /// <summary>
        ///
        /// </summary>
        Data,
        /// <summary>
        ///
        /// </summary>
        DataPlussummary,
        /// <summary>
        ///
        /// </summary>
        Summary,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ObservabilityApiErrorResponseMetaTimeoutResultKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ObservabilityApiErrorResponseMetaTimeoutResultKind value)
        {
            return value switch
            {
                ObservabilityApiErrorResponseMetaTimeoutResultKind.Data => "data",
                ObservabilityApiErrorResponseMetaTimeoutResultKind.DataPlussummary => "data+summary",
                ObservabilityApiErrorResponseMetaTimeoutResultKind.Summary => "summary",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ObservabilityApiErrorResponseMetaTimeoutResultKind? ToEnum(string value)
        {
            return value switch
            {
                "data" => ObservabilityApiErrorResponseMetaTimeoutResultKind.Data,
                "data+summary" => ObservabilityApiErrorResponseMetaTimeoutResultKind.DataPlussummary,
                "summary" => ObservabilityApiErrorResponseMetaTimeoutResultKind.Summary,
                _ => null,
            };
        }
    }
}