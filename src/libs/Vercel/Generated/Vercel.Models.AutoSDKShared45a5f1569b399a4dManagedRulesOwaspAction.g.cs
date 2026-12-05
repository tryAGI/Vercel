
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction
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
    public static class AutoSDKShared45a5f1569b399a4dManagedRulesOwaspActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Challenge => "challenge",
                AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Challenge,
                "deny" => AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dManagedRulesOwaspAction.Log,
                _ => null,
            };
        }
    }
}