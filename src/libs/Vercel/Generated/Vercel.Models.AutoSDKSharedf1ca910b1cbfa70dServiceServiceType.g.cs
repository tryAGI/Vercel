
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Service kind (Service.type). Omitted for schemas that do not define one.
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dServiceServiceType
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
    public static class AutoSDKSharedf1ca910b1cbfa70dServiceServiceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dServiceServiceType value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Cron => "cron",
                AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Job => "job",
                AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Web => "web",
                AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dServiceServiceType? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Cron,
                "job" => AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Job,
                "web" => AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Web,
                "worker" => AutoSDKSharedf1ca910b1cbfa70dServiceServiceType.Worker,
                _ => null,
            };
        }
    }
}