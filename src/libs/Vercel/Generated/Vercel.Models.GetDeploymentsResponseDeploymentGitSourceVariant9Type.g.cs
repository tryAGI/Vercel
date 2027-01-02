
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDeploymentsResponseDeploymentGitSourceVariant9Type
    {
        /// <summary>
        ///
        /// </summary>
        Bitbucket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentGitSourceVariant9TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentGitSourceVariant9Type value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentGitSourceVariant9Type.Bitbucket => "bitbucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentGitSourceVariant9Type? ToEnum(string value)
        {
            return value switch
            {
                "bitbucket" => GetDeploymentsResponseDeploymentGitSourceVariant9Type.Bitbucket,
                _ => null,
            };
        }
    }
}