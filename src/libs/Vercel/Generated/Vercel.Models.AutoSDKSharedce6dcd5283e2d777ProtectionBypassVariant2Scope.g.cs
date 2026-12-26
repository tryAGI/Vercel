
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2Scope
    {
        /// <summary>
        ///
        /// </summary>
        AppAutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2Scope value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2Scope.AppAutomationBypass => "app-automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2Scope? ToEnum(string value)
        {
            return value switch
            {
                "app-automation-bypass" => AutoSDKSharedce6dcd5283e2d777ProtectionBypassVariant2Scope.AppAutomationBypass,
                _ => null,
            };
        }
    }
}