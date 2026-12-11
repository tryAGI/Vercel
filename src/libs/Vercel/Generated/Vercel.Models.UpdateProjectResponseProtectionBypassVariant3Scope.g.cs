
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectResponseProtectionBypassVariant3Scope
    {
        /// <summary>
        ///
        /// </summary>
        AutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectResponseProtectionBypassVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectResponseProtectionBypassVariant3Scope value)
        {
            return value switch
            {
                UpdateProjectResponseProtectionBypassVariant3Scope.AutomationBypass => "automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectResponseProtectionBypassVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "automation-bypass" => UpdateProjectResponseProtectionBypassVariant3Scope.AutomationBypass,
                _ => null,
            };
        }
    }
}