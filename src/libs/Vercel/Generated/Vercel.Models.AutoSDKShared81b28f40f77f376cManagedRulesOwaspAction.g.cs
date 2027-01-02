
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction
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
    public static class AutoSDKShared81b28f40f77f376cManagedRulesOwaspActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Challenge => "challenge",
                AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Challenge,
                "deny" => AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cManagedRulesOwaspAction.Log,
                _ => null,
            };
        }
    }
}