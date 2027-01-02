
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Service kind (Service.type). Omitted for schemas that do not define one.
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777ServiceServiceType
    {
        /// <summary>
        ///
        /// </summary>
        Cron,
        /// <summary>
        ///
        /// </summary>
        Job,
        /// <summary>
        ///
        /// </summary>
        Web,
        /// <summary>
        ///
        /// </summary>
        Worker,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce6dcd5283e2d777ServiceServiceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777ServiceServiceType value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Cron => "cron",
                AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Job => "job",
                AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Web => "web",
                AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777ServiceServiceType? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Cron,
                "job" => AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Job,
                "web" => AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Web,
                "worker" => AutoSDKSharedce6dcd5283e2d777ServiceServiceType.Worker,
                _ => null,
            };
        }
    }
}