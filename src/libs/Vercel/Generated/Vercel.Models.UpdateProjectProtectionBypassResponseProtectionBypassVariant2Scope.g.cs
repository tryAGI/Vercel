
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectProtectionBypassResponseProtectionBypassVariant2Scope
    {
        /// <summary>
        ///
        /// </summary>
        AppAutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectProtectionBypassResponseProtectionBypassVariant2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectProtectionBypassResponseProtectionBypassVariant2Scope value)
        {
            return value switch
            {
                UpdateProjectProtectionBypassResponseProtectionBypassVariant2Scope.AppAutomationBypass => "app-automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectProtectionBypassResponseProtectionBypassVariant2Scope? ToEnum(string value)
        {
            return value switch
            {
                "app-automation-bypass" => UpdateProjectProtectionBypassResponseProtectionBypassVariant2Scope.AppAutomationBypass,
                _ => null,
            };
        }
    }
}