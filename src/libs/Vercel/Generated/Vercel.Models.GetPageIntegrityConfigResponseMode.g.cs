
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseMode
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
    public static class GetPageIntegrityConfigResponseModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseMode value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseMode.Enforce => "enforce",
                GetPageIntegrityConfigResponseMode.ReportOnly => "report-only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseMode? ToEnum(string value)
        {
            return value switch
            {
                "enforce" => GetPageIntegrityConfigResponseMode.Enforce,
                "report-only" => GetPageIntegrityConfigResponseMode.ReportOnly,
                _ => null,
            };
        }
    }
}