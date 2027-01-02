
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseRuntimeFindingType
    {
        /// <summary>
        ///
        /// </summary>
        StrictDynamicDetected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseRuntimeFindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseRuntimeFindingType value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseRuntimeFindingType.StrictDynamicDetected => "strict_dynamic_detected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseRuntimeFindingType? ToEnum(string value)
        {
            return value switch
            {
                "strict_dynamic_detected" => GetPageIntegrityConfigResponseRuntimeFindingType.StrictDynamicDetected,
                _ => null,
            };
        }
    }
}