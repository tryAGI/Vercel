
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroup> Groups { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxMicrofrontendsGroupsPerTeam")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MaxMicrofrontendsGroupsPerTeam { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxMicrofrontendsPerGroup")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MaxMicrofrontendsPerGroup { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponse" /> class.
        /// </summary>
        /// <param name="groups"></param>
        /// <param name="maxMicrofrontendsGroupsPerTeam"></param>
        /// <param name="maxMicrofrontendsPerGroup"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponse(
            global::System.Collections.Generic.IList<global::Vercel.GetMicrofrontendsGroupsResponseGroup> groups,
            double maxMicrofrontendsGroupsPerTeam,
            double maxMicrofrontendsPerGroup)
        {
            this.Groups = groups ?? throw new global::System.ArgumentNullException(nameof(groups));
            this.MaxMicrofrontendsGroupsPerTeam = maxMicrofrontendsGroupsPerTeam;
            this.MaxMicrofrontendsPerGroup = maxMicrofrontendsPerGroup;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponse" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponse()
        {
        }

    }
}