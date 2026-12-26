
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction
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
    public static class AutoSDKShared03d33be0e43013fdManagedRulesOwaspActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Challenge => "challenge",
                AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Deny => "deny",
                AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Challenge,
                "deny" => AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Deny,
                "log" => AutoSDKShared03d33be0e43013fdManagedRulesOwaspAction.Log,
                _ => null,
            };
        }
    }
}