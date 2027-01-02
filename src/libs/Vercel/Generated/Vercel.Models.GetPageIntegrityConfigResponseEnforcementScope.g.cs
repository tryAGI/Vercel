
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseEnforcementScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Preview,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityConfigResponseEnforcementScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseEnforcementScope value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseEnforcementScope.All => "all",
                GetPageIntegrityConfigResponseEnforcementScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseEnforcementScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetPageIntegrityConfigResponseEnforcementScope.All,
                "preview" => GetPageIntegrityConfigResponseEnforcementScope.Preview,
                _ => null,
            };
        }
    }
}