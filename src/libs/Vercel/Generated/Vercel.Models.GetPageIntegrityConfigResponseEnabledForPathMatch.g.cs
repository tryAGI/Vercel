
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseEnabledForPathMatch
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
    public static class GetPageIntegrityConfigResponseEnabledForPathMatchExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseEnabledForPathMatch value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseEnabledForPathMatch.Equals => "equals",
                GetPageIntegrityConfigResponseEnabledForPathMatch.PathToRegexp => "path-to-regexp",
                GetPageIntegrityConfigResponseEnabledForPathMatch.Regex => "regex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseEnabledForPathMatch? ToEnum(string value)
        {
            return value switch
            {
                "equals" => GetPageIntegrityConfigResponseEnabledForPathMatch.Equals,
                "path-to-regexp" => GetPageIntegrityConfigResponseEnabledForPathMatch.PathToRegexp,
                "regex" => GetPageIntegrityConfigResponseEnabledForPathMatch.Regex,
                _ => null,
            };
        }
    }
}