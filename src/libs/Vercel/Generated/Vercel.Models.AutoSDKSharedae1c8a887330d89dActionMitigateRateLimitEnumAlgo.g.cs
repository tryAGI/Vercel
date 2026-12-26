
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo
    {
        /// <summary>
        ///
        /// </summary>
        FixedWindow,
        /// <summary>
        ///
        /// </summary>
        TokenBucket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgoExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo value)
        {
            return value switch
            {
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo.FixedWindow => "fixed_window",
                AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo.TokenBucket => "token_bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo? ToEnum(string value)
        {
            return value switch
            {
                "fixed_window" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo.FixedWindow,
                "token_bucket" => AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnumAlgo.TokenBucket,
                _ => null,
            };
        }
    }
}