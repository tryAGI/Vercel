
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Where was the deployment created from. Best-effort guess for metrics only — not authoritative; do not gate behavior on it.<br/>
    /// Example: cli
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource
    {
        /// <summary>
        ///
        /// </summary>
        ApiTriggerGitDeploy,
        /// <summary>
        ///
        /// </summary>
        Cli,
        /// <summary>
        ///
        /// </summary>
        CloneRepo,
        /// <summary>
        ///
        /// </summary>
        Drop,
        /// <summary>
        ///
        /// </summary>
        Git,
        /// <summary>
        ///
        /// </summary>
        GitDeployHook,
        /// <summary>
        ///
        /// </summary>
        Import,
        /// <summary>
        ///
        /// </summary>
        ImportRepo,
        /// <summary>
        ///
        /// </summary>
        Redeploy,
        /// <summary>
        ///
        /// </summary>
        V0Web,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.ApiTriggerGitDeploy => "api-trigger-git-deploy",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Cli => "cli",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.CloneRepo => "clone/repo",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Drop => "drop",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Git => "git",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.GitDeployHook => "git-deploy-hook",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Import => "import",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.ImportRepo => "import/repo",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Redeploy => "redeploy",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.V0Web => "v0-web",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource? ToEnum(string value)
        {
            return value switch
            {
                "api-trigger-git-deploy" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.ApiTriggerGitDeploy,
                "cli" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Cli,
                "clone/repo" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.CloneRepo,
                "drop" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Drop,
                "git" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Git,
                "git-deploy-hook" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.GitDeployHook,
                "import" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Import,
                "import/repo" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.ImportRepo,
                "redeploy" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.Redeploy,
                "v0-web" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentSource.V0Web,
                _ => null,
            };
        }
    }
}