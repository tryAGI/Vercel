
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The substate of a deployment when `readyState` is `READY`: - `STAGED`: production does not serve the deployment. - `ROLLING`: a rolling release sends part of the production traffic to the deployment. - `PROMOTED`: Vercel promoted the deployment to serve production traffic. The value stays after a newer deployment takes production.
    /// </summary>
    public enum GetDeploymentsResponseDeploymentReadySubstate
    {
        /// <summary>
        /// - `STAGED`: production does not serve the deployment. - `ROLLING`: a rolling release sends part of the production traffic to the deployment. - `PROMOTED`: Vercel promoted the deployment to serve production traffic. The value stays after a newer deployment takes production.
        /// </summary>
        Promoted,
        /// <summary>
        /// - `STAGED`: production does not serve the deployment. - `ROLLING`: a rolling release sends part of the production traffic to the deployment. - `PROMOTED`: Vercel promoted the deployment to serve production traffic. The value stays after a newer deployment takes production.
        /// </summary>
        Rolling,
        /// <summary>
        /// - `STAGED`: production does not serve the deployment. - `ROLLING`: a rolling release sends part of the production traffic to the deployment. - `PROMOTED`: Vercel promoted the deployment to serve production traffic. The value stays after a newer deployment takes production.
        /// </summary>
        Staged,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentReadySubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentReadySubstate value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentReadySubstate.Promoted => "PROMOTED",
                GetDeploymentsResponseDeploymentReadySubstate.Rolling => "ROLLING",
                GetDeploymentsResponseDeploymentReadySubstate.Staged => "STAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentReadySubstate? ToEnum(string value)
        {
            return value switch
            {
                "PROMOTED" => GetDeploymentsResponseDeploymentReadySubstate.Promoted,
                "ROLLING" => GetDeploymentsResponseDeploymentReadySubstate.Rolling,
                "STAGED" => GetDeploymentsResponseDeploymentReadySubstate.Staged,
                _ => null,
            };
        }
    }
}