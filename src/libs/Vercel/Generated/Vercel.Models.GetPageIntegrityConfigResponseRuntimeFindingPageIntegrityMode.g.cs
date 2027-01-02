
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode
    {
        /// <summary>
        ///
        /// </summary>
        Enforce,
        /// <summary>
        ///
        /// </summary>
        ReportOnly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode.Enforce => "enforce",
                GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode.ReportOnly => "report-only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode? ToEnum(string value)
        {
            return value switch
            {
                "enforce" => GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode.Enforce,
                "report-only" => GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode.ReportOnly,
                _ => null,
            };
        }
    }
}