
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum CancelDeploymentResponseReadyState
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
    public static class CancelDeploymentResponseReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CancelDeploymentResponseReadyState value)
        {
            return value switch
            {
                CancelDeploymentResponseReadyState.Blocked => "BLOCKED",
                CancelDeploymentResponseReadyState.Building => "BUILDING",
                CancelDeploymentResponseReadyState.Canceled => "CANCELED",
                CancelDeploymentResponseReadyState.Error => "ERROR",
                CancelDeploymentResponseReadyState.Initializing => "INITIALIZING",
                CancelDeploymentResponseReadyState.Queued => "QUEUED",
                CancelDeploymentResponseReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CancelDeploymentResponseReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => CancelDeploymentResponseReadyState.Blocked,
                "BUILDING" => CancelDeploymentResponseReadyState.Building,
                "CANCELED" => CancelDeploymentResponseReadyState.Canceled,
                "ERROR" => CancelDeploymentResponseReadyState.Error,
                "INITIALIZING" => CancelDeploymentResponseReadyState.Initializing,
                "QUEUED" => CancelDeploymentResponseReadyState.Queued,
                "READY" => CancelDeploymentResponseReadyState.Ready,
                _ => null,
            };
        }
    }
}