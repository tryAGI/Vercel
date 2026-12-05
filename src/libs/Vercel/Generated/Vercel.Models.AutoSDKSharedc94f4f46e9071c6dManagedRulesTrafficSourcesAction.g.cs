
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction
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
    public static class AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Challenge => "challenge",
                AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Deny => "deny",
                AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Challenge,
                "deny" => AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Deny,
                "log" => AutoSDKSharedc94f4f46e9071c6dManagedRulesTrafficSourcesAction.Log,
                _ => null,
            };
        }
    }
}