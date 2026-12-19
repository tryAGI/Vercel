
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroupGroup
    {
        /// <summary>
        /// Timestamp (ms since epoch) for when the microfrontends group was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public double? CreatedAt { get; set; }

        /// <summary>
        /// Whether Preview Deployments can link to branches with the same name in other Git repositories. Changes to this option are only reflected on new deployments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enablePolyrepoBranchRouting")]
        public bool? EnablePolyrepoBranchRouting { get; set; }

        /// <summary>
        /// Which environment requests to projects that aren't built for that branch/environment should fall back to. Options are: - `SAME_ENV` - Always falls back to the same environment (preview -&gt; preview, or custom env -&gt; custom env with same slug) - `PRODUCTION` - Always falls back to production. - string - The name of a custom environment from the default app. Changes to this option are only reflected on new deployments. If undefined, uses `PRODUCTION` to preserve existing behavior for now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallbackEnvironment")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FallbackEnvironment { get; set; }

        /// <summary>
        /// A unique identifier for the group of microfrontends. All related microfrontend projects will share this group ID. Example: mfe_12HKQaOmR5t5Uy6vdcQsNIiZgHGB
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// A human readable name for the microfrontends group. This is used to display the microfrontends group in the UI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// A slugified version of {@link MicrofrontendsGroup.name}.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Slug { get; set; }

        /// <summary>
        /// Timestamp (ms since epoch) for when the microfrontends group was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public double? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupGroup" /> class.
        /// </summary>
        /// <param name="fallbackEnvironment">
        /// Which environment requests to projects that aren't built for that branch/environment should fall back to. Options are: - `SAME_ENV` - Always falls back to the same environment (preview -&gt; preview, or custom env -&gt; custom env with same slug) - `PRODUCTION` - Always falls back to production. - string - The name of a custom environment from the default app. Changes to this option are only reflected on new deployments. If undefined, uses `PRODUCTION` to preserve existing behavior for now.
        /// </param>
        /// <param name="id">
        /// A unique identifier for the group of microfrontends. All related microfrontend projects will share this group ID. Example: mfe_12HKQaOmR5t5Uy6vdcQsNIiZgHGB
        /// </param>
        /// <param name="name">
        /// A human readable name for the microfrontends group. This is used to display the microfrontends group in the UI.
        /// </param>
        /// <param name="slug">
        /// A slugified version of {@link MicrofrontendsGroup.name}.
        /// </param>
        /// <param name="createdAt">
        /// Timestamp (ms since epoch) for when the microfrontends group was created.
        /// </param>
        /// <param name="enablePolyrepoBranchRouting">
        /// Whether Preview Deployments can link to branches with the same name in other Git repositories. Changes to this option are only reflected on new deployments.
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp (ms since epoch) for when the microfrontends group was last updated.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroupGroup(
            string fallbackEnvironment,
            string id,
            string name,
            string slug,
            double? createdAt,
            bool? enablePolyrepoBranchRouting,
            double? updatedAt)
        {
            this.CreatedAt = createdAt;
            this.EnablePolyrepoBranchRouting = enablePolyrepoBranchRouting;
            this.FallbackEnvironment = fallbackEnvironment ?? throw new global::System.ArgumentNullException(nameof(fallbackEnvironment));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Slug = slug ?? throw new global::System.ArgumentNullException(nameof(slug));
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupGroup" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroupGroup()
        {
        }

    }
}