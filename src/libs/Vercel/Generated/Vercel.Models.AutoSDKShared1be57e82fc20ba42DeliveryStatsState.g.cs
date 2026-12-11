
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42DeliveryStatsState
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
    public static class AutoSDKShared1be57e82fc20ba42DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Failing => "failing",
                AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Healthy => "healthy",
                AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Failing,
                "healthy" => AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Healthy,
                "unknown" => AutoSDKShared1be57e82fc20ba42DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}