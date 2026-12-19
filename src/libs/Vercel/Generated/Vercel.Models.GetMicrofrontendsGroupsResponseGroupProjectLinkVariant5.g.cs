
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public double? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployHooks")]
        public global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5DeployHook>? DeployHooks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gitCredentialId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GitCredentialId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Owner { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("productionBranch")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProductionBranch { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Slug { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceless")]
        public bool? Sourceless { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5TypeJsonConverter))]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public double? UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uuid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Uuid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaceUuid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceUuid { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5" /> class.
        /// </summary>
        /// <param name="gitCredentialId"></param>
        /// <param name="name"></param>
        /// <param name="owner"></param>
        /// <param name="productionBranch"></param>
        /// <param name="slug"></param>
        /// <param name="uuid"></param>
        /// <param name="workspaceUuid"></param>
        /// <param name="createdAt"></param>
        /// <param name="deployHooks"></param>
        /// <param name="sourceless"></param>
        /// <param name="type"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5(
            string gitCredentialId,
            string name,
            string owner,
            string productionBranch,
            string slug,
            string uuid,
            string workspaceUuid,
            double? createdAt,
            global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5DeployHook>? deployHooks,
            bool? sourceless,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5Type type,
            double? updatedAt)
        {
            this.CreatedAt = createdAt;
            this.DeployHooks = deployHooks;
            this.GitCredentialId = gitCredentialId ?? throw new global::System.ArgumentNullException(nameof(gitCredentialId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Owner = owner ?? throw new global::System.ArgumentNullException(nameof(owner));
            this.ProductionBranch = productionBranch ?? throw new global::System.ArgumentNullException(nameof(productionBranch));
            this.Slug = slug ?? throw new global::System.ArgumentNullException(nameof(slug));
            this.Sourceless = sourceless;
            this.Type = type;
            this.UpdatedAt = updatedAt;
            this.Uuid = uuid ?? throw new global::System.ArgumentNullException(nameof(uuid));
            this.WorkspaceUuid = workspaceUuid ?? throw new global::System.ArgumentNullException(nameof(workspaceUuid));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5()
        {
        }

    }
}