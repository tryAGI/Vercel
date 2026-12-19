
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3Scope
    {
        /// <summary>
        ///
        /// </summary>
        AutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3Scope value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3Scope.AutomationBypass => "automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "automation-bypass" => AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant3Scope.AutomationBypass,
                _ => null,
            };
        }
    }
}