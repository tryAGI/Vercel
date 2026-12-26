
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo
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
    public static class AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgoExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo value)
        {
            return value switch
            {
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo.FixedWindow => "fixed_window",
                AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo.TokenBucket => "token_bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo? ToEnum(string value)
        {
            return value switch
            {
                "fixed_window" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo.FixedWindow,
                "token_bucket" => AutoSDKSharedc5fab1e14b9d66f1RulesetsRateLimitAlgo.TokenBucket,
                _ => null,
            };
        }
    }
}