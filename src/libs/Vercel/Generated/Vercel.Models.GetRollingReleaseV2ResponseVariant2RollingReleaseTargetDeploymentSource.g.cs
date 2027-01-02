
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Where was the deployment created from. Best-effort guess for metrics only — not authoritative; do not gate behavior on it.<br/>
    /// Example: cli
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource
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
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.ApiTriggerGitDeploy => "api-trigger-git-deploy",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Cli => "cli",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.CloneRepo => "clone/repo",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Drop => "drop",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Git => "git",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.GitDeployHook => "git-deploy-hook",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Import => "import",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.ImportRepo => "import/repo",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Redeploy => "redeploy",
                GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.V0Web => "v0-web",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource? ToEnum(string value)
        {
            return value switch
            {
                "api-trigger-git-deploy" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.ApiTriggerGitDeploy,
                "cli" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Cli,
                "clone/repo" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.CloneRepo,
                "drop" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Drop,
                "git" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Git,
                "git-deploy-hook" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.GitDeployHook,
                "import" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Import,
                "import/repo" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.ImportRepo,
                "redeploy" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.Redeploy,
                "v0-web" => GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeploymentSource.V0Web,
                _ => null,
            };
        }
    }
}