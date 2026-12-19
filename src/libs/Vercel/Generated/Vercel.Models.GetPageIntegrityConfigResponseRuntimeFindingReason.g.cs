
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseRuntimeFindingReason
    {
        /// <summary>
        ///
        /// </summary>
        StrictDynamic,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseRuntimeFindingReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseRuntimeFindingReason value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseRuntimeFindingReason.StrictDynamic => "strict_dynamic",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseRuntimeFindingReason? ToEnum(string value)
        {
            return value switch
            {
                "strict_dynamic" => GetPageIntegrityConfigResponseRuntimeFindingReason.StrictDynamic,
                _ => null,
            };
        }
    }
}