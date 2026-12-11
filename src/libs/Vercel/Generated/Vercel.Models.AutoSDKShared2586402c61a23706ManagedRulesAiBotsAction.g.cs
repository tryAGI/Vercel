
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction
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
    public static class AutoSDKShared2586402c61a23706ManagedRulesAiBotsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Challenge => "challenge",
                AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Deny => "deny",
                AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Challenge,
                "deny" => AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Deny,
                "log" => AutoSDKShared2586402c61a23706ManagedRulesAiBotsAction.Log,
                _ => null,
            };
        }
    }
}