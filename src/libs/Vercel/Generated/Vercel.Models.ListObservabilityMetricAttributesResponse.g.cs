
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListObservabilityMetricAttributesResponse
    {
        /// <summary>
        /// Name of the custom metric.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Attribute keys observed for the metric in the selected projects and activity window.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Attributes { get; set; }

        /// <summary>
        /// Pagination details for this page of results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListObservabilityMetricAttributesResponsePagination Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricAttributesResponse" /> class.
        /// </summary>
        /// <param name="metric">
        /// Name of the custom metric.
        /// </param>
        /// <param name="attributes">
        /// Attribute keys observed for the metric in the selected projects and activity window.
        /// </param>
        /// <param name="pagination">
        /// Pagination details for this page of results.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListObservabilityMetricAttributesResponse(
            string metric,
            global::System.Collections.Generic.IList<string> attributes,
            global::Vercel.ListObservabilityMetricAttributesResponsePagination pagination)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Attributes = attributes ?? throw new global::System.ArgumentNullException(nameof(attributes));
            this.Pagination = pagination ?? throw new global::System.ArgumentNullException(nameof(pagination));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricAttributesResponse" /> class.
        /// </summary>
        public ListObservabilityMetricAttributesResponse()
        {
        }

    }
}