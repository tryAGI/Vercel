
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo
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
    public static class AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgoExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo value)
        {
            return value switch
            {
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo.FixedWindow => "fixed_window",
                AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo.TokenBucket => "token_bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo? ToEnum(string value)
        {
            return value switch
            {
                "fixed_window" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo.FixedWindow,
                "token_bucket" => AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo.TokenBucket,
                _ => null,
            };
        }
    }
}