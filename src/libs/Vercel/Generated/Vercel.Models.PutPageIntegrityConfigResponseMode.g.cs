
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigResponseMode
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
    public static class PutPageIntegrityConfigResponseModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseMode value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseMode.Enforce => "enforce",
                PutPageIntegrityConfigResponseMode.ReportOnly => "report-only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseMode? ToEnum(string value)
        {
            return value switch
            {
                "enforce" => PutPageIntegrityConfigResponseMode.Enforce,
                "report-only" => PutPageIntegrityConfigResponseMode.ReportOnly,
                _ => null,
            };
        }
    }
}