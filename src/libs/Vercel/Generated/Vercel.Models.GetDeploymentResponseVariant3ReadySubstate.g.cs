
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The substate of a deployment when `readyState` is `READY`: - `STAGED`: production does not serve the deployment. - `ROLLING`: a rolling release sends part of the production traffic to the deployment. - `PROMOTED`: Vercel promoted the deployment to serve production traffic. The value stays after a newer deployment takes production.
    /// </summary>
    public enum GetDeploymentResponseVariant3ReadySubstate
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
    public static class GetDeploymentResponseVariant3ReadySubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentResponseVariant3ReadySubstate value)
        {
            return value switch
            {
                GetDeploymentResponseVariant3ReadySubstate.Promoted => "PROMOTED",
                GetDeploymentResponseVariant3ReadySubstate.Rolling => "ROLLING",
                GetDeploymentResponseVariant3ReadySubstate.Staged => "STAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentResponseVariant3ReadySubstate? ToEnum(string value)
        {
            return value switch
            {
                "PROMOTED" => GetDeploymentResponseVariant3ReadySubstate.Promoted,
                "ROLLING" => GetDeploymentResponseVariant3ReadySubstate.Rolling,
                "STAGED" => GetDeploymentResponseVariant3ReadySubstate.Staged,
                _ => null,
            };
        }
    }
}