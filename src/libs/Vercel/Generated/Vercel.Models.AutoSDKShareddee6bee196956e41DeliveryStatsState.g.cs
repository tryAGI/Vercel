
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41DeliveryStatsState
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
    public static class AutoSDKShareddee6bee196956e41DeliveryStatsStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41DeliveryStatsState value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41DeliveryStatsState.Failing => "failing",
                AutoSDKShareddee6bee196956e41DeliveryStatsState.Healthy => "healthy",
                AutoSDKShareddee6bee196956e41DeliveryStatsState.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41DeliveryStatsState? ToEnum(string value)
        {
            return value switch
            {
                "failing" => AutoSDKShareddee6bee196956e41DeliveryStatsState.Failing,
                "healthy" => AutoSDKShareddee6bee196956e41DeliveryStatsState.Healthy,
                "unknown" => AutoSDKShareddee6bee196956e41DeliveryStatsState.Unknown,
                _ => null,
            };
        }
    }
}