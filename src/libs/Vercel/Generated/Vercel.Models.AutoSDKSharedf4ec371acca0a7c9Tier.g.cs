
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9Tier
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
    public static class AutoSDKSharedf4ec371acca0a7c9TierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9Tier value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9Tier.Critical => "critical",
                AutoSDKSharedf4ec371acca0a7c9Tier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9Tier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKSharedf4ec371acca0a7c9Tier.Critical,
                "priority" => AutoSDKSharedf4ec371acca0a7c9Tier.Priority,
                _ => null,
            };
        }
    }
}