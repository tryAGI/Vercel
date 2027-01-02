
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290Tier
    {
        /// <summary>
        ///
        /// </summary>
        Critical,
        /// <summary>
        ///
        /// </summary>
        Priority,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared443e1d9f8bda4290TierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290Tier value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290Tier.Critical => "critical",
                AutoSDKShared443e1d9f8bda4290Tier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290Tier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKShared443e1d9f8bda4290Tier.Critical,
                "priority" => AutoSDKShared443e1d9f8bda4290Tier.Priority,
                _ => null,
            };
        }
    }
}