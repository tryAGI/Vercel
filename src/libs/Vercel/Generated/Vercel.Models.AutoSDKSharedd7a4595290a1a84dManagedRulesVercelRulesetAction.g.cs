
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction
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
    public static class AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Challenge => "challenge",
                AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Challenge,
                "deny" => AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dManagedRulesVercelRulesetAction.Log,
                _ => null,
            };
        }
    }
}