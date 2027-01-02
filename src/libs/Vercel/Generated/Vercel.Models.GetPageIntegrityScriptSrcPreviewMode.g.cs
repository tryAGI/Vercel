
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityScriptSrcPreviewMode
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
    public static class GetPageIntegrityScriptSrcPreviewModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityScriptSrcPreviewMode value)
        {
            return value switch
            {
                GetPageIntegrityScriptSrcPreviewMode.Enforce => "enforce",
                GetPageIntegrityScriptSrcPreviewMode.ReportOnly => "report-only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityScriptSrcPreviewMode? ToEnum(string value)
        {
            return value switch
            {
                "enforce" => GetPageIntegrityScriptSrcPreviewMode.Enforce,
                "report-only" => GetPageIntegrityScriptSrcPreviewMode.ReportOnly,
                _ => null,
            };
        }
    }
}