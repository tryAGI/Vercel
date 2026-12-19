
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDeploymentsResponseDeploymentGitSourceVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Github,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentGitSourceVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentGitSourceVariant2Type value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentGitSourceVariant2Type.Github => "github",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentGitSourceVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "github" => GetDeploymentsResponseDeploymentGitSourceVariant2Type.Github,
                _ => null,
            };
        }
    }
}