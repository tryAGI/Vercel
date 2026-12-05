
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The Git source the deployment was created from, if any.
    /// </summary>
    public sealed partial class GetDeploymentsResponseDeploymentGitSourceVariant12
    {
        /// <summary>
        /// Base URL for repository API calls at the processing primary placement.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiBaseUrl")]
        public string? ApiBaseUrl { get; set; }

        /// <summary>
        /// HTTPS clone URL for build-container.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloneUrl")]
        public string? CloneUrl { get; set; }

        /// <summary>
        /// Entire remote-helper clone URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entireCloneUrl")]
        public string? EntireCloneUrl { get; set; }

        /// <summary>
        /// Entire project/repository slug pieces, hydrated from the linked project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        public string? Owner { get; set; }

        /// <summary>
        /// Entire web/repository path such as `/et/acme/api`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prId")]
        public double? PrId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ref")]
        public string? Ref { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo")]
        public string? Repo { get; set; }

        /// <summary>
        /// Stable Entire repository id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha")]
        public string? Sha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetDeploymentsResponseDeploymentGitSourceVariant12TypeJsonConverter))]
        public global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant12Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant12" /> class.
        /// </summary>
        /// <param name="repoId">
        /// Stable Entire repository id.
        /// </param>
        /// <param name="apiBaseUrl">
        /// Base URL for repository API calls at the processing primary placement.
        /// </param>
        /// <param name="cloneUrl">
        /// HTTPS clone URL for build-container.
        /// </param>
        /// <param name="entireCloneUrl">
        /// Entire remote-helper clone URL.
        /// </param>
        /// <param name="owner">
        /// Entire project/repository slug pieces, hydrated from the linked project.
        /// </param>
        /// <param name="path">
        /// Entire web/repository path such as `/et/acme/api`.
        /// </param>
        /// <param name="prId"></param>
        /// <param name="ref"></param>
        /// <param name="repo"></param>
        /// <param name="sha"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentsResponseDeploymentGitSourceVariant12(
            string repoId,
            string? apiBaseUrl,
            string? cloneUrl,
            string? entireCloneUrl,
            string? owner,
            string? path,
            double? prId,
            string? @ref,
            string? repo,
            string? sha,
            global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant12Type type)
        {
            this.ApiBaseUrl = apiBaseUrl;
            this.CloneUrl = cloneUrl;
            this.EntireCloneUrl = entireCloneUrl;
            this.Owner = owner;
            this.Path = path;
            this.PrId = prId;
            this.Ref = @ref;
            this.Repo = repo;
            this.RepoId = repoId ?? throw new global::System.ArgumentNullException(nameof(repoId));
            this.Sha = sha;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant12" /> class.
        /// </summary>
        public GetDeploymentsResponseDeploymentGitSourceVariant12()
        {
        }

    }
}