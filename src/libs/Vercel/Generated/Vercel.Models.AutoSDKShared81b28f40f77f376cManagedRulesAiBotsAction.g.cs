
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction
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
    public static class AutoSDKShared81b28f40f77f376cManagedRulesAiBotsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Challenge => "challenge",
                AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Challenge,
                "deny" => AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cManagedRulesAiBotsAction.Log,
                _ => null,
            };
        }
    }
}