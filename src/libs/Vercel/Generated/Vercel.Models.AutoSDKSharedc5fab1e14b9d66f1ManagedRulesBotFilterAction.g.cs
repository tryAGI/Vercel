
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction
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
    public static class AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Challenge => "challenge",
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Deny => "deny",
                AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Challenge,
                "deny" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Deny,
                "log" => AutoSDKSharedc5fab1e14b9d66f1ManagedRulesBotFilterAction.Log,
                _ => null,
            };
        }
    }
}