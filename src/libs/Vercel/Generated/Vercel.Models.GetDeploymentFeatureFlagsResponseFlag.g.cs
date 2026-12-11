
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDeploymentFeatureFlagsResponseFlag
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultValue")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, double?, global::System.Collections.Generic.IList<object>, object, bool?>))]
        public global::Vercel.OneOf<string, double?, global::System.Collections.Generic.IList<object>, object, bool?>? DefaultValue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::System.Collections.Generic.IList<global::Vercel.GetDeploymentFeatureFlagsResponseFlagOption>? Options { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("origin")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::Vercel.GetDeploymentFeatureFlagsResponseFlagOrigin>))]
        public global::Vercel.OneOf<string, global::Vercel.GetDeploymentFeatureFlagsResponseFlagOrigin>? Origin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectMismatch")]
        public bool? ProjectMismatch { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Slug { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentFeatureFlagsResponseFlag" /> class.
        /// </summary>
        /// <param name="slug"></param>
        /// <param name="defaultValue"></param>
        /// <param name="description"></param>
        /// <param name="options"></param>
        /// <param name="origin"></param>
        /// <param name="projectMismatch"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentFeatureFlagsResponseFlag(
            string slug,
            global::Vercel.OneOf<string, double?, global::System.Collections.Generic.IList<object>, object, bool?>? defaultValue,
            string? description,
            global::System.Collections.Generic.IList<global::Vercel.GetDeploymentFeatureFlagsResponseFlagOption>? options,
            global::Vercel.OneOf<string, global::Vercel.GetDeploymentFeatureFlagsResponseFlagOrigin>? origin,
            bool? projectMismatch)
        {
            this.DefaultValue = defaultValue;
            this.Description = description;
            this.Options = options;
            this.Origin = origin;
            this.ProjectMismatch = projectMismatch;
            this.Slug = slug ?? throw new global::System.ArgumentNullException(nameof(slug));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentFeatureFlagsResponseFlag" /> class.
        /// </summary>
        public GetDeploymentFeatureFlagsResponseFlag()
        {
        }

    }
}