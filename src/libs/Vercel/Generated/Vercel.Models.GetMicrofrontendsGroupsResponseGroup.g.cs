
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroup
    {
        /// <summary>
        /// The microfrontends configuration schema. See https://vercel.com/docs/microfrontends/configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupConfig? Config { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configDeploymentId")]
        public string? ConfigDeploymentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetMicrofrontendsGroupsResponseGroupGroup Group { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projects")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProject> Projects { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroup" /> class.
        /// </summary>
        /// <param name="group"></param>
        /// <param name="projects"></param>
        /// <param name="config">
        /// The microfrontends configuration schema. See https://vercel.com/docs/microfrontends/configuration.
        /// </param>
        /// <param name="configDeploymentId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroup(
            global::Vercel.GetMicrofrontendsGroupsResponseGroupGroup group,
            global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroupProject> projects,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupConfig? config,
            string? configDeploymentId)
        {
            this.Config = config;
            this.ConfigDeploymentId = configDeploymentId;
            this.Group = group ?? throw new global::System.ArgumentNullException(nameof(group));
            this.Projects = projects ?? throw new global::System.ArgumentNullException(nameof(projects));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroup" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroup()
        {
        }

    }
}