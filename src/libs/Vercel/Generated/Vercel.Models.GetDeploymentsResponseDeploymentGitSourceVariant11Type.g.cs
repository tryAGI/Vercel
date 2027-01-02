
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDeploymentsResponseDeploymentGitSourceVariant11Type
    {
        /// <summary>
        ///
        /// </summary>
        CursorOrigin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetDeploymentsResponseDeploymentGitSourceVariant11TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDeploymentsResponseDeploymentGitSourceVariant11Type value)
        {
            return value switch
            {
                GetDeploymentsResponseDeploymentGitSourceVariant11Type.CursorOrigin => "cursor-origin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDeploymentsResponseDeploymentGitSourceVariant11Type? ToEnum(string value)
        {
            return value switch
            {
                "cursor-origin" => GetDeploymentsResponseDeploymentGitSourceVariant11Type.CursorOrigin,
                _ => null,
            };
        }
    }
}