
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum AutoSDKShared0b8c91e844246e90ReadyState
    {
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Building,
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Initializing,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Ready,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0b8c91e844246e90ReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0b8c91e844246e90ReadyState value)
        {
            return value switch
            {
                AutoSDKShared0b8c91e844246e90ReadyState.Blocked => "BLOCKED",
                AutoSDKShared0b8c91e844246e90ReadyState.Building => "BUILDING",
                AutoSDKShared0b8c91e844246e90ReadyState.Canceled => "CANCELED",
                AutoSDKShared0b8c91e844246e90ReadyState.Error => "ERROR",
                AutoSDKShared0b8c91e844246e90ReadyState.Initializing => "INITIALIZING",
                AutoSDKShared0b8c91e844246e90ReadyState.Queued => "QUEUED",
                AutoSDKShared0b8c91e844246e90ReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0b8c91e844246e90ReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => AutoSDKShared0b8c91e844246e90ReadyState.Blocked,
                "BUILDING" => AutoSDKShared0b8c91e844246e90ReadyState.Building,
                "CANCELED" => AutoSDKShared0b8c91e844246e90ReadyState.Canceled,
                "ERROR" => AutoSDKShared0b8c91e844246e90ReadyState.Error,
                "INITIALIZING" => AutoSDKShared0b8c91e844246e90ReadyState.Initializing,
                "QUEUED" => AutoSDKShared0b8c91e844246e90ReadyState.Queued,
                "READY" => AutoSDKShared0b8c91e844246e90ReadyState.Ready,
                _ => null,
            };
        }
    }
}