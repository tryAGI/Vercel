
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7ea5917ad1f09105Type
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
    public static class AutoSDKShared7ea5917ad1f09105TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7ea5917ad1f09105Type value)
        {
            return value switch
            {
                AutoSDKShared7ea5917ad1f09105Type.Cron => "cron",
                AutoSDKShared7ea5917ad1f09105Type.Job => "job",
                AutoSDKShared7ea5917ad1f09105Type.Web => "web",
                AutoSDKShared7ea5917ad1f09105Type.Worker => "worker",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7ea5917ad1f09105Type? ToEnum(string value)
        {
            return value switch
            {
                "cron" => AutoSDKShared7ea5917ad1f09105Type.Cron,
                "job" => AutoSDKShared7ea5917ad1f09105Type.Job,
                "web" => AutoSDKShared7ea5917ad1f09105Type.Web,
                "worker" => AutoSDKShared7ea5917ad1f09105Type.Worker,
                _ => null,
            };
        }
    }
}