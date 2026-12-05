
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction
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
    public static class AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Challenge => "challenge",
                AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Deny => "deny",
                AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Challenge,
                "deny" => AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Deny,
                "log" => AutoSDKSharedc096c4bc447c535aManagedRulesBotProtectionAction.Log,
                _ => null,
            };
        }
    }
}