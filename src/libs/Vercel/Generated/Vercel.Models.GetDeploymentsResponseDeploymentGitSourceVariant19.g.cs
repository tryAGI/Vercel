
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The Git source the deployment was created from, if any.
    /// </summary>
    public sealed partial class GetDeploymentsResponseDeploymentGitSourceVariant19
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitMetadata")]
        public global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant19CommitMetadata? CommitMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Org { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ref")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ref { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Repo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoId")]
        public string? RepoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoPushedAt")]
        public double? RepoPushedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetDeploymentsResponseDeploymentGitSourceVariant19TypeJsonConverter))]
        public global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant19Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant19" /> class.
        /// </summary>
        /// <param name="org"></param>
        /// <param name="ref"></param>
        /// <param name="repo"></param>
        /// <param name="sha"></param>
        /// <param name="commitMetadata"></param>
        /// <param name="repoId"></param>
        /// <param name="repoPushedAt"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentsResponseDeploymentGitSourceVariant19(
            string org,
            string @ref,
            string repo,
            string sha,
            global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant19CommitMetadata? commitMetadata,
            string? repoId,
            double? repoPushedAt,
            global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant19Type type)
        {
            this.CommitMetadata = commitMetadata;
            this.Org = org ?? throw new global::System.ArgumentNullException(nameof(org));
            this.Ref = @ref ?? throw new global::System.ArgumentNullException(nameof(@ref));
            this.Repo = repo ?? throw new global::System.ArgumentNullException(nameof(repo));
            this.RepoId = repoId;
            this.RepoPushedAt = repoPushedAt;
            this.Sha = sha ?? throw new global::System.ArgumentNullException(nameof(sha));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant19" /> class.
        /// </summary>
        public GetDeploymentsResponseDeploymentGitSourceVariant19()
        {
        }

    }
}