
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcd253ea16218d670Trigger
    {
        /// <summary>
        ///
        /// </summary>
        Queue,
        /// <summary>
        ///
        /// </summary>
        Schedule,
        /// <summary>
        ///
        /// </summary>
        Workflow,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcd253ea16218d670TriggerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcd253ea16218d670Trigger value)
        {
            return value switch
            {
                AutoSDKSharedcd253ea16218d670Trigger.Queue => "queue",
                AutoSDKSharedcd253ea16218d670Trigger.Schedule => "schedule",
                AutoSDKSharedcd253ea16218d670Trigger.Workflow => "workflow",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcd253ea16218d670Trigger? ToEnum(string value)
        {
            return value switch
            {
                "queue" => AutoSDKSharedcd253ea16218d670Trigger.Queue,
                "schedule" => AutoSDKSharedcd253ea16218d670Trigger.Schedule,
                "workflow" => AutoSDKSharedcd253ea16218d670Trigger.Workflow,
                _ => null,
            };
        }
    }
}