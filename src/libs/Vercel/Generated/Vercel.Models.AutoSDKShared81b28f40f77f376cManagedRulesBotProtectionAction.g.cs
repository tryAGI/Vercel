
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction
    {
        /// <summary>
        ///
        /// </summary>
        Challenge,
        /// <summary>
        ///
        /// </summary>
        Deny,
        /// <summary>
        ///
        /// </summary>
        Log,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Challenge => "challenge",
                AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Challenge,
                "deny" => AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cManagedRulesBotProtectionAction.Log,
                _ => null,
            };
        }
    }
}