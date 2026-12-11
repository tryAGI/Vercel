
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcd253ea16218d670Type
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
    public static class AutoSDKSharedcd253ea16218d670TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcd253ea16218d670Type value)
        {
            return value switch
            {
                AutoSDKSharedcd253ea16218d670Type.Cron => "cron",
                AutoSDKSharedcd253ea16218d670Type.Job => "job",
                AutoSDKSharedcd253ea16218d670Type.Web => "web",
                AutoSDKSharedcd253ea16218d670Type.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcd253ea16218d670Type? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKSharedcd253ea16218d670Type.Cron,
                "job" => AutoSDKSharedcd253ea16218d670Type.Job,
                "web" => AutoSDKSharedcd253ea16218d670Type.Web,
                "worker" => AutoSDKSharedcd253ea16218d670Type.Worker,
                _ => null,
            };
        }
    }
}