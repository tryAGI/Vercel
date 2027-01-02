
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3Scope
    {
        /// <summary>
        ///
        /// </summary>
        AutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3Scope value)
        {
            return value switch
            {
                GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3Scope.AutomationBypass => "automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "automation-bypass" => GetMicrofrontendsInGroupResponseProjectProtectionBypassVariant3Scope.AutomationBypass,
                _ => null,
            };
        }
    }
}