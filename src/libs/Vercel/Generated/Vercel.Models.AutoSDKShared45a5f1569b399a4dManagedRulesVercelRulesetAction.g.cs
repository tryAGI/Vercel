
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction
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
    public static class AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Challenge => "challenge",
                AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Challenge,
                "deny" => AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dManagedRulesVercelRulesetAction.Log,
                _ => null,
            };
        }
    }
}