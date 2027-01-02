
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777Tier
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
    public static class AutoSDKSharedce6dcd5283e2d777TierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777Tier value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777Tier.Critical => "critical",
                AutoSDKSharedce6dcd5283e2d777Tier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777Tier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKSharedce6dcd5283e2d777Tier.Critical,
                "priority" => AutoSDKSharedce6dcd5283e2d777Tier.Priority,
                _ => null,
            };
        }
    }
}