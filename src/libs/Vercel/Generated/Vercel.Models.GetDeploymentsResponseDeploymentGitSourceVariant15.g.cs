
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The Git source the deployment was created from, if any.
    /// </summary>
    public sealed partial class GetDeploymentsResponseDeploymentGitSourceVariant15
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("host")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Host { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org")]
        public string? Org { get; set; }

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
        public string? Repo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RepoId { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetDeploymentsResponseDeploymentGitSourceVariant15TypeJsonConverter))]
        public global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant15Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant15" /> class.
        /// </summary>
        /// <param name="host"></param>
        /// <param name="ref"></param>
        /// <param name="repoId"></param>
        /// <param name="sha"></param>
        /// <param name="org"></param>
        /// <param name="repo"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentsResponseDeploymentGitSourceVariant15(
            string host,
            string @ref,
            double repoId,
            string sha,
            string? org,
            string? repo,
            global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant15Type type)
        {
            this.Host = host ?? throw new global::System.ArgumentNullException(nameof(host));
            this.Org = org;
            this.Ref = @ref ?? throw new global::System.ArgumentNullException(nameof(@ref));
            this.Repo = repo;
            this.RepoId = repoId;
            this.Sha = sha ?? throw new global::System.ArgumentNullException(nameof(sha));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant15" /> class.
        /// </summary>
        public GetDeploymentsResponseDeploymentGitSourceVariant15()
        {
        }

    }
}