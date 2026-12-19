
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Service kind (Service.type). Omitted for schemas that do not define one.
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9ServiceServiceType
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
    public static class AutoSDKSharedf4ec371acca0a7c9ServiceServiceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9ServiceServiceType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Cron => "cron",
                AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Job => "job",
                AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Web => "web",
                AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9ServiceServiceType? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Cron,
                "job" => AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Job,
                "web" => AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Web,
                "worker" => AutoSDKSharedf4ec371acca0a7c9ServiceServiceType.Worker,
                _ => null,
            };
        }
    }
}