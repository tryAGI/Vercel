
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Team and optional projects whose data the query includes.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestScope
    {
        /// <summary>
        /// ID of the team that owns the data. Must match the `teamId` query parameter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        /// IDs of the projects included in the query. Custom metrics default to all accessible projects. Some products require a project list, such as Speed Insights, which checks Plus access per project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectIds")]
        public global::System.Collections.Generic.IList<string>? ProjectIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestScope" /> class.
        /// </summary>
        /// <param name="ownerId">
        /// ID of the team that owns the data. Must match the `teamId` query parameter.
        /// </param>
        /// <param name="projectIds">
        /// IDs of the projects included in the query. Custom metrics default to all accessible projects. Some products require a project list, such as Speed Insights, which checks Plus access per project.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestScope(
            string ownerId,
            global::System.Collections.Generic.IList<string>? projectIds)
        {
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.ProjectIds = projectIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestScope" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestScope()
        {
        }

    }
}