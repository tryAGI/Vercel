
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4Tier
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
    public static class AutoSDKShared4765e3a2571255a4TierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4Tier value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4Tier.Critical => "critical",
                AutoSDKShared4765e3a2571255a4Tier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4Tier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKShared4765e3a2571255a4Tier.Critical,
                "priority" => AutoSDKShared4765e3a2571255a4Tier.Priority,
                _ => null,
            };
        }
    }
}