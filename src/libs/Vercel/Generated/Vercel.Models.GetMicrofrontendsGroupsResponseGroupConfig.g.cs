
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The microfrontends configuration schema. See https://vercel.com/docs/microfrontends/configuration.
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroupConfig
    {
        /// <summary>
        /// See https://openapi.vercel.sh/microfrontends.json.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("$schema")]
        public string? x_schema { get; set; }

        /// <summary>
        /// Mapping of Vercel project names to their microfrontend configurations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("applications")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Applications { get; set; }

        /// <summary>
        /// Optional configuration options for the microfrontend.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupConfigOptions? Options { get; set; }

        /// <summary>
        /// The version of the microfrontends config schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetMicrofrontendsGroupsResponseGroupConfigVersionJsonConverter))]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupConfigVersion? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupConfig" /> class.
        /// </summary>
        /// <param name="applications">
        /// Mapping of Vercel project names to their microfrontend configurations.
        /// </param>
        /// <param name="x_schema">
        /// See https://openapi.vercel.sh/microfrontends.json.
        /// </param>
        /// <param name="options">
        /// Optional configuration options for the microfrontend.
        /// </param>
        /// <param name="version">
        /// The version of the microfrontends config schema.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroupConfig(
            object applications,
            string? x_schema,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupConfigOptions? options,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupConfigVersion? version)
        {
            this.x_schema = x_schema;
            this.Applications = applications ?? throw new global::System.ArgumentNullException(nameof(applications));
            this.Options = options;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupConfig" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroupConfig()
        {
        }

    }
}