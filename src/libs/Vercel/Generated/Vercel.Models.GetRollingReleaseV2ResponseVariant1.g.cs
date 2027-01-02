
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant1
    {
        /// <summary>
        /// The project's v1 rolling release, as GET /v1/projects/{idOrName}/rolling-release returns it
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rollingRelease")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant1RollingRelease? RollingRelease { get; set; }

        /// <summary>
        /// Rolling releases v1 owns the project<br/>
        /// Example: v1
        /// </summary>
        /// <example>v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseV2ResponseVariant1VersionJsonConverter))]
        public global::Vercel.GetRollingReleaseV2ResponseVariant1Version Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant1" /> class.
        /// </summary>
        /// <param name="rollingRelease">
        /// The project's v1 rolling release, as GET /v1/projects/{idOrName}/rolling-release returns it
        /// </param>
        /// <param name="version">
        /// Rolling releases v1 owns the project<br/>
        /// Example: v1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant1(
            global::Vercel.GetRollingReleaseV2ResponseVariant1RollingRelease? rollingRelease,
            global::Vercel.GetRollingReleaseV2ResponseVariant1Version version)
        {
            this.RollingRelease = rollingRelease;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant1" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant1()
        {
        }

    }
}