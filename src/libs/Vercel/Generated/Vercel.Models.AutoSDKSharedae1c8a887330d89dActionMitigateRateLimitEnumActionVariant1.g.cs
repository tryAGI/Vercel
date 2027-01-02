
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1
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
    public static class AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1 value)
        {
            return value switch
            {
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Challenge => "challenge",
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Deny => "deny",
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Log => "log",
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Challenge,
                "deny" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Deny,
                "log" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.Log,
                "rate_limit" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumActionVariant1.RateLimit,
                _ => null,
            };
        }
    }
}