
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigResponseEnforcementScope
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
    public static class PutPageIntegrityConfigResponseEnforcementScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseEnforcementScope value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseEnforcementScope.All => "all",
                PutPageIntegrityConfigResponseEnforcementScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseEnforcementScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => PutPageIntegrityConfigResponseEnforcementScope.All,
                "preview" => PutPageIntegrityConfigResponseEnforcementScope.Preview,
                _ => null,
            };
        }
    }
}