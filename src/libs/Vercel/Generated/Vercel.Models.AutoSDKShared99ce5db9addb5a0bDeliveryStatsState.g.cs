
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ce5db9addb5a0bDeliveryStatsState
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
    public static class AutoSDKShared99ce5db9addb5a0bDeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ce5db9addb5a0bDeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Failing => "failing",
                AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Healthy => "healthy",
                AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ce5db9addb5a0bDeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Failing,
                "healthy" => AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Healthy,
                "unknown" => AutoSDKShared99ce5db9addb5a0bDeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}