
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1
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
        /// <summary>
        ///
        /// </summary>
        RateLimit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1 value)
        {
            return value switch
            {
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Challenge => "challenge",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Deny => "deny",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Log => "log",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Challenge,
                "deny" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Deny,
                "log" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.Log,
                "rate_limit" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1.RateLimit,
                _ => null,
            };
        }
    }
}