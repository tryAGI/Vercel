
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedae1c8a887330d89dActionMitigateAction
    {
        /// <summary>
        ///
        /// </summary>
        Bypass,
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
        /// <summary>
        ///
        /// </summary>
        RateLimit,
        /// <summary>
        ///
        /// </summary>
        Redirect,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedae1c8a887330d89dActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedae1c8a887330d89dActionMitigateAction value)
        {
            return value switch
            {
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.Bypass => "bypass",
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.Challenge => "challenge",
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.Deny => "deny",
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.Log => "log",
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.RateLimit => "rate_limit",
                AutoSDKSharedae1c8a887330d89dActionMitigateAction.Redirect => "redirect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedae1c8a887330d89dActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.Bypass,
                "challenge" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.Challenge,
                "deny" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.Deny,
                "log" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.Log,
                "rate_limit" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.RateLimit,
                "redirect" => AutoSDKSharedae1c8a887330d89dActionMitigateAction.Redirect,
                _ => null,
            };
        }
    }
}