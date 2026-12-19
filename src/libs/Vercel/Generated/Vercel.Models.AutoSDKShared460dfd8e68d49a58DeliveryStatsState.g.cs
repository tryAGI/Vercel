
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared460dfd8e68d49a58DeliveryStatsState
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
    public static class AutoSDKShared460dfd8e68d49a58DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared460dfd8e68d49a58DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Failing => "failing",
                AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Healthy => "healthy",
                AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared460dfd8e68d49a58DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Failing,
                "healthy" => AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Healthy,
                "unknown" => AutoSDKShared460dfd8e68d49a58DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}