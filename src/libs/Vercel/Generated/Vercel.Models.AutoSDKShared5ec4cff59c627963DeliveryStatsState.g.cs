
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5ec4cff59c627963DeliveryStatsState
    {
        /// <summary>
        ///
        /// </summary>
        Failing,
        /// <summary>
        ///
        /// </summary>
        Healthy,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5ec4cff59c627963DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5ec4cff59c627963DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShared5ec4cff59c627963DeliveryStatsState.Failing => "failing",
                AutoSDKShared5ec4cff59c627963DeliveryStatsState.Healthy => "healthy",
                AutoSDKShared5ec4cff59c627963DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5ec4cff59c627963DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShared5ec4cff59c627963DeliveryStatsState.Failing,
                "healthy" => AutoSDKShared5ec4cff59c627963DeliveryStatsState.Healthy,
                "unknown" => AutoSDKShared5ec4cff59c627963DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}