
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigResponseEnabledForPathMatch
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
    public static class PutPageIntegrityConfigResponseEnabledForPathMatchExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseEnabledForPathMatch value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseEnabledForPathMatch.Equals => "equals",
                PutPageIntegrityConfigResponseEnabledForPathMatch.PathToRegexp => "path-to-regexp",
                PutPageIntegrityConfigResponseEnabledForPathMatch.Regex => "regex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseEnabledForPathMatch? ToEnum(string value)
        {
            return value switch
            {
                "equals" => PutPageIntegrityConfigResponseEnabledForPathMatch.Equals,
                "path-to-regexp" => PutPageIntegrityConfigResponseEnabledForPathMatch.PathToRegexp,
                "regex" => PutPageIntegrityConfigResponseEnabledForPathMatch.Regex,
                _ => null,
            };
        }
    }
}