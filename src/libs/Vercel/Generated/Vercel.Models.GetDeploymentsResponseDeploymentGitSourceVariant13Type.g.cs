
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDeploymentsResponseDeploymentGitSourceVariant13Type
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentGitSourceVariant13TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentGitSourceVariant13Type value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentGitSourceVariant13Type.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentGitSourceVariant13Type? ToEnum(string value)
        {
            return value switch
            {
                "custom" => GetDeploymentsResponseDeploymentGitSourceVariant13Type.Custom,
                _ => null,
            };
        }
    }
}