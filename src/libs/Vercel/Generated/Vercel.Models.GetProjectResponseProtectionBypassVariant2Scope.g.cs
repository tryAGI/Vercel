
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProjectResponseProtectionBypassVariant2Scope
    {
        /// <summary>
        ///
        /// </summary>
        AppAutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProjectResponseProtectionBypassVariant2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProjectResponseProtectionBypassVariant2Scope value)
        {
            return value switch
            {
                GetProjectResponseProtectionBypassVariant2Scope.AppAutomationBypass => "app-automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProjectResponseProtectionBypassVariant2Scope? ToEnum(string value)
        {
            return value switch
            {
                "app-automation-bypass" => GetProjectResponseProtectionBypassVariant2Scope.AppAutomationBypass,
                _ => null,
            };
        }
    }
}