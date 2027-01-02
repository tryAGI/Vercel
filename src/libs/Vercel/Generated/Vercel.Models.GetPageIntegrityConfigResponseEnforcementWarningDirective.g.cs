
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseEnforcementWarningDirective
    {
        /// <summary>
        ///
        /// </summary>
        DefaultSrc,
        /// <summary>
        ///
        /// </summary>
        ScriptSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseEnforcementWarningDirectiveExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseEnforcementWarningDirective value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseEnforcementWarningDirective.DefaultSrc => "default-src",
                GetPageIntegrityConfigResponseEnforcementWarningDirective.ScriptSrc => "script-src",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseEnforcementWarningDirective? ToEnum(string value)
        {
            return value switch
            {
                "default-src" => GetPageIntegrityConfigResponseEnforcementWarningDirective.DefaultSrc,
                "script-src" => GetPageIntegrityConfigResponseEnforcementWarningDirective.ScriptSrc,
                _ => null,
            };
        }
    }
}