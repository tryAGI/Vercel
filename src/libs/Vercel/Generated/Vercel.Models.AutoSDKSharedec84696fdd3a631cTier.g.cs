
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedec84696fdd3a631cTier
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
    public static class AutoSDKSharedec84696fdd3a631cTierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedec84696fdd3a631cTier value)
        {
            return value switch
            {
                AutoSDKSharedec84696fdd3a631cTier.Critical => "critical",
                AutoSDKSharedec84696fdd3a631cTier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedec84696fdd3a631cTier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKSharedec84696fdd3a631cTier.Critical,
                "priority" => AutoSDKSharedec84696fdd3a631cTier.Priority,
                _ => null,
            };
        }
    }
}