
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectResponseProtectionBypassVariant2Scope
    {
        /// <summary>
        ///
        /// </summary>
        AppAutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectResponseProtectionBypassVariant2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectResponseProtectionBypassVariant2Scope value)
        {
            return value switch
            {
                UpdateProjectResponseProtectionBypassVariant2Scope.AppAutomationBypass => "app-automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectResponseProtectionBypassVariant2Scope? ToEnum(string value)
        {
            return value switch
            {
                "app-automation-bypass" => UpdateProjectResponseProtectionBypassVariant2Scope.AppAutomationBypass,
                _ => null,
            };
        }
    }
}