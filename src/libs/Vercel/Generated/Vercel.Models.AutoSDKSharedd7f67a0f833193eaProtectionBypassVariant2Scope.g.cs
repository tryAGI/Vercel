
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2Scope
    {
        /// <summary>
        ///
        /// </summary>
        AppAutomationBypass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2Scope value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2Scope.AppAutomationBypass => "app-automation-bypass",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2Scope? ToEnum(string value)
        {
            return value switch
            {
                "app-automation-bypass" => AutoSDKSharedd7f67a0f833193eaProtectionBypassVariant2Scope.AppAutomationBypass,
                _ => null,
            };
        }
    }
}