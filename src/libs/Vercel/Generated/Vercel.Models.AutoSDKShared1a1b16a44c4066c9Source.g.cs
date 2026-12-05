
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Where was the deployment created from. Best-effort guess for metrics only — not authoritative; do not gate behavior on it.<br/>
    /// Example: cli
    /// </summary>
    public enum AutoSDKShared1a1b16a44c4066c9Source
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
    public static class AutoSDKShared1a1b16a44c4066c9SourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a1b16a44c4066c9Source value)
        {
            return value switch
            {
                AutoSDKShared1a1b16a44c4066c9Source.ApiTriggerGitDeploy => "api-trigger-git-deploy",
                AutoSDKShared1a1b16a44c4066c9Source.Cli => "cli",
                AutoSDKShared1a1b16a44c4066c9Source.CloneRepo => "clone/repo",
                AutoSDKShared1a1b16a44c4066c9Source.Drop => "drop",
                AutoSDKShared1a1b16a44c4066c9Source.Git => "git",
                AutoSDKShared1a1b16a44c4066c9Source.GitDeployHook => "git-deploy-hook",
                AutoSDKShared1a1b16a44c4066c9Source.Import => "import",
                AutoSDKShared1a1b16a44c4066c9Source.ImportRepo => "import/repo",
                AutoSDKShared1a1b16a44c4066c9Source.Redeploy => "redeploy",
                AutoSDKShared1a1b16a44c4066c9Source.V0Web => "v0-web",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a1b16a44c4066c9Source? ToEnum(string value)
        {
            return value switch
            {
                "api-trigger-git-deploy" => AutoSDKShared1a1b16a44c4066c9Source.ApiTriggerGitDeploy,
                "cli" => AutoSDKShared1a1b16a44c4066c9Source.Cli,
                "clone/repo" => AutoSDKShared1a1b16a44c4066c9Source.CloneRepo,
                "drop" => AutoSDKShared1a1b16a44c4066c9Source.Drop,
                "git" => AutoSDKShared1a1b16a44c4066c9Source.Git,
                "git-deploy-hook" => AutoSDKShared1a1b16a44c4066c9Source.GitDeployHook,
                "import" => AutoSDKShared1a1b16a44c4066c9Source.Import,
                "import/repo" => AutoSDKShared1a1b16a44c4066c9Source.ImportRepo,
                "redeploy" => AutoSDKShared1a1b16a44c4066c9Source.Redeploy,
                "v0-web" => AutoSDKShared1a1b16a44c4066c9Source.V0Web,
                _ => null,
            };
        }
    }
}