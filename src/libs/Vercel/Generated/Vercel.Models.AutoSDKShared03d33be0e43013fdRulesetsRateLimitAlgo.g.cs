
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo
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
    public static class AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgoExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo value)
        {
            return value switch
            {
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo.FixedWindow => "fixed_window",
                AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo.TokenBucket => "token_bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo? ToEnum(string value)
        {
            return value switch
            {
                "fixed_window" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo.FixedWindow,
                "token_bucket" => AutoSDKShared03d33be0e43013fdRulesetsRateLimitAlgo.TokenBucket,
                _ => null,
            };
        }
    }
}