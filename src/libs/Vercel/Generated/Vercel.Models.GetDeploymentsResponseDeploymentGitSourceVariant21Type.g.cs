
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDeploymentsResponseDeploymentGitSourceVariant21Type
    {
        /// <summary>
        ///
        /// </summary>
        Entire,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentGitSourceVariant21TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentGitSourceVariant21Type value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentGitSourceVariant21Type.Entire => "entire",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentGitSourceVariant21Type? ToEnum(string value)
        {
            return value switch
            {
                "entire" => GetDeploymentsResponseDeploymentGitSourceVariant21Type.Entire,
                _ => null,
            };
        }
    }
}