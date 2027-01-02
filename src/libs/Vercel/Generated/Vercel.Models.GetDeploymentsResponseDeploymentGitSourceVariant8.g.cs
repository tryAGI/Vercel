
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The Git source the deployment was created from, if any.
    /// </summary>
    public sealed partial class GetDeploymentsResponseDeploymentGitSourceVariant8
    {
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
        [global::System.Text.Json.Serialization.JsonPropertyName("repoUuid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepoUuid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha")]
        public string? Sha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetDeploymentsResponseDeploymentGitSourceVariant8TypeJsonConverter))]
        public global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant8Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaceUuid")]
        public string? WorkspaceUuid { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant8" /> class.
        /// </summary>
        /// <param name="repoUuid"></param>
        /// <param name="prId"></param>
        /// <param name="ref"></param>
        /// <param name="sha"></param>
        /// <param name="type"></param>
        /// <param name="workspaceUuid"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentsResponseDeploymentGitSourceVariant8(
            string repoUuid,
            double? prId,
            string? @ref,
            string? sha,
            global::Vercel.GetDeploymentsResponseDeploymentGitSourceVariant8Type type,
            string? workspaceUuid)
        {
            this.PrId = prId;
            this.Ref = @ref;
            this.RepoUuid = repoUuid ?? throw new global::System.ArgumentNullException(nameof(repoUuid));
            this.Sha = sha;
            this.Type = type;
            this.WorkspaceUuid = workspaceUuid;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentsResponseDeploymentGitSourceVariant8" /> class.
        /// </summary>
        public GetDeploymentsResponseDeploymentGitSourceVariant8()
        {
        }

    }
}