
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7ea5917ad1f09105Trigger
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
    public static class AutoSDKShared7ea5917ad1f09105TriggerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7ea5917ad1f09105Trigger value)
        {
            return value switch
            {
                AutoSDKShared7ea5917ad1f09105Trigger.Queue => "queue",
                AutoSDKShared7ea5917ad1f09105Trigger.Schedule => "schedule",
                AutoSDKShared7ea5917ad1f09105Trigger.Workflow => "workflow",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7ea5917ad1f09105Trigger? ToEnum(string value)
        {
            return value switch
            {
                "queue" => AutoSDKShared7ea5917ad1f09105Trigger.Queue,
                "schedule" => AutoSDKShared7ea5917ad1f09105Trigger.Schedule,
                "workflow" => AutoSDKShared7ea5917ad1f09105Trigger.Workflow,
                _ => null,
            };
        }
    }
}