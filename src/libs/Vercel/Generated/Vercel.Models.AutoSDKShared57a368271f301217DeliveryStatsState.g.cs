
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared57a368271f301217DeliveryStatsState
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
    public static class AutoSDKShared57a368271f301217DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared57a368271f301217DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShared57a368271f301217DeliveryStatsState.Failing => "failing",
                AutoSDKShared57a368271f301217DeliveryStatsState.Healthy => "healthy",
                AutoSDKShared57a368271f301217DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared57a368271f301217DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShared57a368271f301217DeliveryStatsState.Failing,
                "healthy" => AutoSDKShared57a368271f301217DeliveryStatsState.Healthy,
                "unknown" => AutoSDKShared57a368271f301217DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}