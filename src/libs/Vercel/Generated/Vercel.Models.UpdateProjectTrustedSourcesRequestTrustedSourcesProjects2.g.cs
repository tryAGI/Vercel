
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProjectTrustedSourcesRequestTrustedSourcesProjects2
    {
        /// <summary>
        /// The label or description of the trusted source
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Optional overrides for the default same-env-by-slug matching. An empty array denies all access and is only allowed for the current project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customAllow")]
        public global::System.Collections.Generic.IList<global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItem>? CustomAllow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTrustedSourcesRequestTrustedSourcesProjects2" /> class.
        /// </summary>
        /// <param name="label">
        /// The label or description of the trusted source
        /// </param>
        /// <param name="customAllow">
        /// Optional overrides for the default same-env-by-slug matching. An empty array denies all access and is only allowed for the current project.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectTrustedSourcesRequestTrustedSourcesProjects2(
            string? label,
            global::System.Collections.Generic.IList<global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItem>? customAllow)
        {
            this.Label = label;
            this.CustomAllow = customAllow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTrustedSourcesRequestTrustedSourcesProjects2" /> class.
        /// </summary>
        public UpdateProjectTrustedSourcesRequestTrustedSourcesProjects2()
        {
        }

    }
}