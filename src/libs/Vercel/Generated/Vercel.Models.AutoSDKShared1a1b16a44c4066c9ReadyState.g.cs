
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum AutoSDKShared1a1b16a44c4066c9ReadyState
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
    public static class AutoSDKShared1a1b16a44c4066c9ReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a1b16a44c4066c9ReadyState value)
        {
            return value switch
            {
                AutoSDKShared1a1b16a44c4066c9ReadyState.Blocked => "BLOCKED",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Building => "BUILDING",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Canceled => "CANCELED",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Error => "ERROR",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Initializing => "INITIALIZING",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Queued => "QUEUED",
                AutoSDKShared1a1b16a44c4066c9ReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a1b16a44c4066c9ReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => AutoSDKShared1a1b16a44c4066c9ReadyState.Blocked,
                "BUILDING" => AutoSDKShared1a1b16a44c4066c9ReadyState.Building,
                "CANCELED" => AutoSDKShared1a1b16a44c4066c9ReadyState.Canceled,
                "ERROR" => AutoSDKShared1a1b16a44c4066c9ReadyState.Error,
                "INITIALIZING" => AutoSDKShared1a1b16a44c4066c9ReadyState.Initializing,
                "QUEUED" => AutoSDKShared1a1b16a44c4066c9ReadyState.Queued,
                "READY" => AutoSDKShared1a1b16a44c4066c9ReadyState.Ready,
                _ => null,
            };
        }
    }
}