
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction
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
    public static class AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Challenge => "challenge",
                AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Challenge,
                "deny" => AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dManagedRulesAiBotsAction.Log,
                _ => null,
            };
        }
    }
}