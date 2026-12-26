
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6DeliveryStatsState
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
    public static class AutoSDKSharedbfbe704ae2498be6DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Failing => "failing",
                AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Healthy => "healthy",
                AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Failing,
                "healthy" => AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Healthy,
                "unknown" => AutoSDKSharedbfbe704ae2498be6DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}