
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction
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
    public static class AutoSDKSharedfaa397f453a1c6e8ActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction value)
        {
            return value switch
            {
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Bypass => "bypass",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Challenge => "challenge",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Deny => "deny",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Log => "log",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.RateLimit => "rate_limit",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Redirect => "redirect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Bypass,
                "challenge" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Challenge,
                "deny" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Deny,
                "log" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Log,
                "rate_limit" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.RateLimit,
                "redirect" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction.Redirect,
                _ => null,
            };
        }
    }
}