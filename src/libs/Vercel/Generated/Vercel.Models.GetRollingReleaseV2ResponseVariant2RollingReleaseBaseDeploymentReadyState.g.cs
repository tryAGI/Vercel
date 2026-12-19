
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState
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
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Blocked => "BLOCKED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Building => "BUILDING",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Canceled => "CANCELED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Error => "ERROR",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Initializing => "INITIALIZING",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Queued => "QUEUED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Blocked,
                "BUILDING" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Building,
                "CANCELED" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Canceled,
                "ERROR" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Error,
                "INITIALIZING" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Initializing,
                "QUEUED" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Queued,
                "READY" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentReadyState.Ready,
                _ => null,
            };
        }
    }
}