
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant2
    {
        /// <summary>
        /// The project's most recent release, or null when none started in the last 90 days
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rollingRelease")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingRelease? RollingRelease { get; set; }

        /// <summary>
        /// Rolling releases v2 owns the project<br/>
        /// Example: v2
        /// </summary>
        /// <example>v2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseV2ResponseVariant2VersionJsonConverter))]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2Version Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2" /> class.
        /// </summary>
        /// <param name="rollingRelease">
        /// The project's most recent release, or null when none started in the last 90 days
        /// </param>
        /// <param name="version">
        /// Rolling releases v2 owns the project<br/>
        /// Example: v2
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant2(
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingRelease? rollingRelease,
            global::Vercel.GetRollingReleaseV2ResponseVariant2Version version)
        {
            this.RollingRelease = rollingRelease;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant2()
        {
        }

    }
}