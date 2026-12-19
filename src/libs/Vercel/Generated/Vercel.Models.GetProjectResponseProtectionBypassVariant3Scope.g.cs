
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProjectResponseProtectionBypassVariant3Scope
    {
        /// <summary>
        ///
        /// </summary>
        AutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProjectResponseProtectionBypassVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProjectResponseProtectionBypassVariant3Scope value)
        {
            return value switch
            {
                GetProjectResponseProtectionBypassVariant3Scope.AutomationBypass => "automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProjectResponseProtectionBypassVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "automation-bypass" => GetProjectResponseProtectionBypassVariant3Scope.AutomationBypass,
                _ => null,
            };
        }
    }
}