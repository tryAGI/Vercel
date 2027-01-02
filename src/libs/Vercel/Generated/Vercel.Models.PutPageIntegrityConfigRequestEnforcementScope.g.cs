
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigRequestEnforcementScope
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
    public static class PutPageIntegrityConfigRequestEnforcementScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigRequestEnforcementScope value)
        {
            return value switch
            {
                PutPageIntegrityConfigRequestEnforcementScope.All => "all",
                PutPageIntegrityConfigRequestEnforcementScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigRequestEnforcementScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => PutPageIntegrityConfigRequestEnforcementScope.All,
                "preview" => PutPageIntegrityConfigRequestEnforcementScope.Preview,
                _ => null,
            };
        }
    }
}