
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction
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
    public static class AutoSDKSharedc096c4bc447c535aManagedRulesOwaspActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Challenge => "challenge",
                AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Deny => "deny",
                AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Challenge,
                "deny" => AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Deny,
                "log" => AutoSDKSharedc096c4bc447c535aManagedRulesOwaspAction.Log,
                _ => null,
            };
        }
    }
}