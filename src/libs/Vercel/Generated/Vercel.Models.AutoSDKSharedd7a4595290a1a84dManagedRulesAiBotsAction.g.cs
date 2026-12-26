
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction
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
    public static class AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Challenge => "challenge",
                AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Deny => "deny",
                AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Challenge,
                "deny" => AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Deny,
                "log" => AutoSDKSharedd7a4595290a1a84dManagedRulesAiBotsAction.Log,
                _ => null,
            };
        }
    }
}