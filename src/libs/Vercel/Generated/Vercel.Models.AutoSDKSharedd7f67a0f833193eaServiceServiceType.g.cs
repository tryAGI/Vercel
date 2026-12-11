
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Service kind (Service.type). Omitted for schemas that do not define one.
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaServiceServiceType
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
    public static class AutoSDKSharedd7f67a0f833193eaServiceServiceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaServiceServiceType value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaServiceServiceType.Cron => "cron",
                AutoSDKSharedd7f67a0f833193eaServiceServiceType.Job => "job",
                AutoSDKSharedd7f67a0f833193eaServiceServiceType.Web => "web",
                AutoSDKSharedd7f67a0f833193eaServiceServiceType.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaServiceServiceType? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKSharedd7f67a0f833193eaServiceServiceType.Cron,
                "job" => AutoSDKSharedd7f67a0f833193eaServiceServiceType.Job,
                "web" => AutoSDKSharedd7f67a0f833193eaServiceServiceType.Web,
                "worker" => AutoSDKSharedd7f67a0f833193eaServiceServiceType.Worker,
                _ => null,
            };
        }
    }
}