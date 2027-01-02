
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseEnforcementWarningReason
    {
        /// <summary>
        ///
        /// </summary>
        StrictDynamic,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseEnforcementWarningReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseEnforcementWarningReason value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseEnforcementWarningReason.StrictDynamic => "strict_dynamic",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseEnforcementWarningReason? ToEnum(string value)
        {
            return value switch
            {
                "strict_dynamic" => GetPageIntegrityConfigResponseEnforcementWarningReason.StrictDynamic,
                _ => null,
            };
        }
    }
}