
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The state of the deployment. `READY` shows that the build is ready. `READY` does not show that production serves the deployment. A new production deployment starts to serve production traffic when `readySubstate` changes to `PROMOTED`.<br/>
    /// Example: READY
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState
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
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Blocked => "BLOCKED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Building => "BUILDING",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Canceled => "CANCELED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Error => "ERROR",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Initializing => "INITIALIZING",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Queued => "QUEUED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Blocked,
                "BUILDING" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Building,
                "CANCELED" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Canceled,
                "ERROR" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Error,
                "INITIALIZING" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Initializing,
                "QUEUED" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Queued,
                "READY" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentReadyState.Ready,
                _ => null,
            };
        }
    }
}