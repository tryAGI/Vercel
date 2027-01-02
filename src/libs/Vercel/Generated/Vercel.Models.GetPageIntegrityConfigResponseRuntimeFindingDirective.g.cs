
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseRuntimeFindingDirective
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
    public static class GetPageIntegrityConfigResponseRuntimeFindingDirectiveExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseRuntimeFindingDirective value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseRuntimeFindingDirective.DefaultSrc => "default-src",
                GetPageIntegrityConfigResponseRuntimeFindingDirective.ScriptSrc => "script-src",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseRuntimeFindingDirective? ToEnum(string value)
        {
            return value switch
            {
                "default-src" => GetPageIntegrityConfigResponseRuntimeFindingDirective.DefaultSrc,
                "script-src" => GetPageIntegrityConfigResponseRuntimeFindingDirective.ScriptSrc,
                _ => null,
            };
        }
    }
}