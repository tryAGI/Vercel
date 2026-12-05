
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction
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
    public static class AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Challenge => "challenge",
                AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Challenge,
                "deny" => AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dManagedRulesTrafficSourcesAction.Log,
                _ => null,
            };
        }
    }
}