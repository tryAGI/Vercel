
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf9b8a32b928ca3f1Tier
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
    public static class AutoSDKSharedf9b8a32b928ca3f1TierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf9b8a32b928ca3f1Tier value)
        {
            return value switch
            {
                AutoSDKSharedf9b8a32b928ca3f1Tier.Critical => "critical",
                AutoSDKSharedf9b8a32b928ca3f1Tier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf9b8a32b928ca3f1Tier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKSharedf9b8a32b928ca3f1Tier.Critical,
                "priority" => AutoSDKSharedf9b8a32b928ca3f1Tier.Priority,
                _ => null,
            };
        }
    }
}