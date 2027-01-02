
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction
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
    public static class AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Challenge => "challenge",
                AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Challenge,
                "deny" => AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cManagedRulesVercelRulesetAction.Log,
                _ => null,
            };
        }
    }
}