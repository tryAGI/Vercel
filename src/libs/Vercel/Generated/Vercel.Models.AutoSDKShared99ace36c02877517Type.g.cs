
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ace36c02877517Type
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
    public static class AutoSDKShared99ace36c02877517TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ace36c02877517Type value)
        {
            return value switch
            {
                AutoSDKShared99ace36c02877517Type.Cron => "cron",
                AutoSDKShared99ace36c02877517Type.Job => "job",
                AutoSDKShared99ace36c02877517Type.Web => "web",
                AutoSDKShared99ace36c02877517Type.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ace36c02877517Type? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKShared99ace36c02877517Type.Cron,
                "job" => AutoSDKShared99ace36c02877517Type.Job,
                "web" => AutoSDKShared99ace36c02877517Type.Web,
                "worker" => AutoSDKShared99ace36c02877517Type.Worker,
                _ => null,
            };
        }
    }
}