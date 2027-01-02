
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction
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
    public static class AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Challenge => "challenge",
                AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Deny => "deny",
                AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Challenge,
                "deny" => AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Deny,
                "log" => AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction.Log,
                _ => null,
            };
        }
    }
}