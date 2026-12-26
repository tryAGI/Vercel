
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9
    {
        /// <summary>
        /// Entire processing-primary repository API base URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiBaseUrl")]
        public string? ApiBaseUrl { get; set; }

        /// <summary>
        /// HTTPS clone URL for Build Container.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloneUrl")]
        public string? CloneUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public double? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployHooks")]
        public global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9DeployHook>? DeployHooks { get; set; }

        /// <summary>
        /// Entire clone URL used by `git-remote-entire`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entireCloneUrl")]
        public string? EntireCloneUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gitCredentialId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GitCredentialId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Owner { get; set; }

        /// <summary>
        /// Entire project id that owns the installation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        /// Entire web/repository path, e.g. `/et/acme/api`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("productionBranch")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProductionBranch { get; set; }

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
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceless")]
        public bool? Sourceless { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9TypeJsonConverter))]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public double? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9" /> class.
        /// </summary>
        /// <param name="gitCredentialId"></param>
        /// <param name="owner"></param>
        /// <param name="ownerId">
        /// Entire project id that owns the installation.
        /// </param>
        /// <param name="productionBranch"></param>
        /// <param name="repo"></param>
        /// <param name="repoId"></param>
        /// <param name="apiBaseUrl">
        /// Entire processing-primary repository API base URL.
        /// </param>
        /// <param name="cloneUrl">
        /// HTTPS clone URL for Build Container.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="deployHooks"></param>
        /// <param name="entireCloneUrl">
        /// Entire clone URL used by `git-remote-entire`.
        /// </param>
        /// <param name="path">
        /// Entire web/repository path, e.g. `/et/acme/api`.
        /// </param>
        /// <param name="sourceless"></param>
        /// <param name="type"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9(
            string gitCredentialId,
            string owner,
            string ownerId,
            string productionBranch,
            string repo,
            string repoId,
            string? apiBaseUrl,
            string? cloneUrl,
            double? createdAt,
            global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9DeployHook>? deployHooks,
            string? entireCloneUrl,
            string? path,
            bool? sourceless,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type type,
            double? updatedAt)
        {
            this.ApiBaseUrl = apiBaseUrl;
            this.CloneUrl = cloneUrl;
            this.CreatedAt = createdAt;
            this.DeployHooks = deployHooks;
            this.EntireCloneUrl = entireCloneUrl;
            this.GitCredentialId = gitCredentialId ?? throw new global::System.ArgumentNullException(nameof(gitCredentialId));
            this.Owner = owner ?? throw new global::System.ArgumentNullException(nameof(owner));
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.Path = path;
            this.ProductionBranch = productionBranch ?? throw new global::System.ArgumentNullException(nameof(productionBranch));
            this.Repo = repo ?? throw new global::System.ArgumentNullException(nameof(repo));
            this.RepoId = repoId ?? throw new global::System.ArgumentNullException(nameof(repoId));
            this.Sourceless = sourceless;
            this.Type = type;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9()
        {
        }

    }
}