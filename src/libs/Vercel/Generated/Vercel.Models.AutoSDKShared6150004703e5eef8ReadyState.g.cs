
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum AutoSDKShared6150004703e5eef8ReadyState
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
    public static class AutoSDKShared6150004703e5eef8ReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6150004703e5eef8ReadyState value)
        {
            return value switch
            {
                AutoSDKShared6150004703e5eef8ReadyState.Blocked => "BLOCKED",
                AutoSDKShared6150004703e5eef8ReadyState.Building => "BUILDING",
                AutoSDKShared6150004703e5eef8ReadyState.Canceled => "CANCELED",
                AutoSDKShared6150004703e5eef8ReadyState.Error => "ERROR",
                AutoSDKShared6150004703e5eef8ReadyState.Initializing => "INITIALIZING",
                AutoSDKShared6150004703e5eef8ReadyState.Queued => "QUEUED",
                AutoSDKShared6150004703e5eef8ReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6150004703e5eef8ReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => AutoSDKShared6150004703e5eef8ReadyState.Blocked,
                "BUILDING" => AutoSDKShared6150004703e5eef8ReadyState.Building,
                "CANCELED" => AutoSDKShared6150004703e5eef8ReadyState.Canceled,
                "ERROR" => AutoSDKShared6150004703e5eef8ReadyState.Error,
                "INITIALIZING" => AutoSDKShared6150004703e5eef8ReadyState.Initializing,
                "QUEUED" => AutoSDKShared6150004703e5eef8ReadyState.Queued,
                "READY" => AutoSDKShared6150004703e5eef8ReadyState.Ready,
                _ => null,
            };
        }
    }
}