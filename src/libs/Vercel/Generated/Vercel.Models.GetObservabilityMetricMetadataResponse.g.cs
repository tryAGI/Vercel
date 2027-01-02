
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityMetricMetadataResponse
    {
        /// <summary>
        /// Team-wide metadata for the metric, or null if none is configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::Vercel.GetObservabilityMetricMetadataResponseMetadata? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityMetricMetadataResponse" /> class.
        /// </summary>
        /// <param name="metadata">
        /// Team-wide metadata for the metric, or null if none is configured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityMetricMetadataResponse(
            global::Vercel.GetObservabilityMetricMetadataResponseMetadata? metadata)
        {
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityMetricMetadataResponse" /> class.
        /// </summary>
        public GetObservabilityMetricMetadataResponse()
        {
        }

    }
}