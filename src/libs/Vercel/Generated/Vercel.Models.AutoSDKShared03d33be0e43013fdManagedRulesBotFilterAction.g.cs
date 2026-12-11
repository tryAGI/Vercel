
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction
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
    public static class AutoSDKShared03d33be0e43013fdManagedRulesBotFilterActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Challenge => "challenge",
                AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Deny => "deny",
                AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Challenge,
                "deny" => AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Deny,
                "log" => AutoSDKShared03d33be0e43013fdManagedRulesBotFilterAction.Log,
                _ => null,
            };
        }
    }
}