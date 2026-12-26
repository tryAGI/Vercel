
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListObservabilityMetricsResponse
    {
        /// <summary>
        /// Metrics matching the filters on this page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.ListObservabilityMetricsResponseMetric> Metrics { get; set; }

        /// <summary>
        /// Pagination details for this page of results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListObservabilityMetricsResponsePagination Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricsResponse" /> class.
        /// </summary>
        /// <param name="metrics">
        /// Metrics matching the filters on this page.
        /// </param>
        /// <param name="pagination">
        /// Pagination details for this page of results.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListObservabilityMetricsResponse(
            global::System.Collections.Generic.IList<global::Vercel.ListObservabilityMetricsResponseMetric> metrics,
            global::Vercel.ListObservabilityMetricsResponsePagination pagination)
        {
            this.Metrics = metrics ?? throw new global::System.ArgumentNullException(nameof(metrics));
            this.Pagination = pagination ?? throw new global::System.ArgumentNullException(nameof(pagination));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricsResponse" /> class.
        /// </summary>
        public ListObservabilityMetricsResponse()
        {
        }

    }
}