
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction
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
    public static class AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Challenge => "challenge",
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Deny => "deny",
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Challenge,
                "deny" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Deny,
                "log" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesAiBotsAction.Log,
                _ => null,
            };
        }
    }
}