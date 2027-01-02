
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Where was the deployment created from. Best-effort guess for metrics only — not authoritative; do not gate behavior on it.<br/>
    /// Example: cli
    /// </summary>
    public enum AutoSDKShared0b8c91e844246e90Source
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
    public static class AutoSDKShared0b8c91e844246e90SourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0b8c91e844246e90Source value)
        {
            return value switch
            {
                AutoSDKShared0b8c91e844246e90Source.ApiTriggerGitDeploy => "api-trigger-git-deploy",
                AutoSDKShared0b8c91e844246e90Source.Cli => "cli",
                AutoSDKShared0b8c91e844246e90Source.CloneRepo => "clone/repo",
                AutoSDKShared0b8c91e844246e90Source.Drop => "drop",
                AutoSDKShared0b8c91e844246e90Source.Git => "git",
                AutoSDKShared0b8c91e844246e90Source.GitDeployHook => "git-deploy-hook",
                AutoSDKShared0b8c91e844246e90Source.Import => "import",
                AutoSDKShared0b8c91e844246e90Source.ImportRepo => "import/repo",
                AutoSDKShared0b8c91e844246e90Source.Redeploy => "redeploy",
                AutoSDKShared0b8c91e844246e90Source.V0Web => "v0-web",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0b8c91e844246e90Source? ToEnum(string value)
        {
            return value switch
            {
                "api-trigger-git-deploy" => AutoSDKShared0b8c91e844246e90Source.ApiTriggerGitDeploy,
                "cli" => AutoSDKShared0b8c91e844246e90Source.Cli,
                "clone/repo" => AutoSDKShared0b8c91e844246e90Source.CloneRepo,
                "drop" => AutoSDKShared0b8c91e844246e90Source.Drop,
                "git" => AutoSDKShared0b8c91e844246e90Source.Git,
                "git-deploy-hook" => AutoSDKShared0b8c91e844246e90Source.GitDeployHook,
                "import" => AutoSDKShared0b8c91e844246e90Source.Import,
                "import/repo" => AutoSDKShared0b8c91e844246e90Source.ImportRepo,
                "redeploy" => AutoSDKShared0b8c91e844246e90Source.Redeploy,
                "v0-web" => AutoSDKShared0b8c91e844246e90Source.V0Web,
                _ => null,
            };
        }
    }
}