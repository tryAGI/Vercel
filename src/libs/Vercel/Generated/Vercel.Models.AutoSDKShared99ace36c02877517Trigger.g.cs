
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ace36c02877517Trigger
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
    public static class AutoSDKShared99ace36c02877517TriggerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ace36c02877517Trigger value)
        {
            return value switch
            {
                AutoSDKShared99ace36c02877517Trigger.Queue => "queue",
                AutoSDKShared99ace36c02877517Trigger.Schedule => "schedule",
                AutoSDKShared99ace36c02877517Trigger.Workflow => "workflow",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ace36c02877517Trigger? ToEnum(string value)
        {
            return value switch
            {
                "queue" => AutoSDKShared99ace36c02877517Trigger.Queue,
                "schedule" => AutoSDKShared99ace36c02877517Trigger.Schedule,
                "workflow" => AutoSDKShared99ace36c02877517Trigger.Workflow,
                _ => null,
            };
        }
    }
}