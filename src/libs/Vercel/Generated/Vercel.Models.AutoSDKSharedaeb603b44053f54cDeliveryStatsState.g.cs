
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedaeb603b44053f54cDeliveryStatsState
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
    public static class AutoSDKSharedaeb603b44053f54cDeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedaeb603b44053f54cDeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Failing => "failing",
                AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Healthy => "healthy",
                AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedaeb603b44053f54cDeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Failing,
                "healthy" => AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Healthy,
                "unknown" => AutoSDKSharedaeb603b44053f54cDeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}