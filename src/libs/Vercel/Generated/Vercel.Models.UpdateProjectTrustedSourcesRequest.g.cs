
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProjectTrustedSourcesRequest
    {
        /// <summary>
        /// Deployment Protection Trusted Sources
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trustedSources")]
        public global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSources? TrustedSources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTrustedSourcesRequest" /> class.
        /// </summary>
        /// <param name="trustedSources">
        /// Deployment Protection Trusted Sources
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectTrustedSourcesRequest(
            global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSources? trustedSources)
        {
            this.TrustedSources = trustedSources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTrustedSourcesRequest" /> class.
        /// </summary>
        public UpdateProjectTrustedSourcesRequest()
        {
        }

    }
}