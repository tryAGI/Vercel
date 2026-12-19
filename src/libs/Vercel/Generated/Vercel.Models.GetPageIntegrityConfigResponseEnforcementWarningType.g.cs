
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseEnforcementWarningType
    {
        /// <summary>
        ///
        /// </summary>
        StrictDynamicDetected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseEnforcementWarningTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseEnforcementWarningType value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseEnforcementWarningType.StrictDynamicDetected => "strict_dynamic_detected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseEnforcementWarningType? ToEnum(string value)
        {
            return value switch
            {
                "strict_dynamic_detected" => GetPageIntegrityConfigResponseEnforcementWarningType.StrictDynamicDetected,
                _ => null,
            };
        }
    }
}