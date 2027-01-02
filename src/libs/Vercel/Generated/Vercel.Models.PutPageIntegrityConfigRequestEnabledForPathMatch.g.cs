
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigRequestEnabledForPathMatch
    {
        /// <summary>
        ///
        /// </summary>
        Equals,
        /// <summary>
        ///
        /// </summary>
        PathToRegexp,
        /// <summary>
        ///
        /// </summary>
        Regex,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutPageIntegrityConfigRequestEnabledForPathMatchExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigRequestEnabledForPathMatch value)
        {
            return value switch
            {
                PutPageIntegrityConfigRequestEnabledForPathMatch.Equals => "equals",
                PutPageIntegrityConfigRequestEnabledForPathMatch.PathToRegexp => "path-to-regexp",
                PutPageIntegrityConfigRequestEnabledForPathMatch.Regex => "regex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigRequestEnabledForPathMatch? ToEnum(string value)
        {
            return value switch
            {
                "equals" => PutPageIntegrityConfigRequestEnabledForPathMatch.Equals,
                "path-to-regexp" => PutPageIntegrityConfigRequestEnabledForPathMatch.PathToRegexp,
                "regex" => PutPageIntegrityConfigRequestEnabledForPathMatch.Regex,
                _ => null,
            };
        }
    }
}