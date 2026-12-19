
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigRequestMode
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
    public static class PutPageIntegrityConfigRequestModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigRequestMode value)
        {
            return value switch
            {
                PutPageIntegrityConfigRequestMode.Enforce => "enforce",
                PutPageIntegrityConfigRequestMode.ReportOnly => "report-only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigRequestMode? ToEnum(string value)
        {
            return value switch
            {
                "enforce" => PutPageIntegrityConfigRequestMode.Enforce,
                "report-only" => PutPageIntegrityConfigRequestMode.ReportOnly,
                _ => null,
            };
        }
    }
}