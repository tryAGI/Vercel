
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Pagination for summaries without `seriesSelection`. Sorting, per-group limits and percent normalization prevent cursor paging.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponsePagination
    {
        /// <summary>
        /// Whether the row limit excluded additional groups from this page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasMore")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Opaque cursor for the next page. If `hasMore` is true and this value is null, the result is truncated and cannot be resumed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponsePagination" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Whether the row limit excluded additional groups from this page.
        /// </param>
        /// <param name="nextCursor">
        /// Opaque cursor for the next page. If `hasMore` is true and this value is null, the result is truncated and cannot be resumed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponsePagination(
            bool hasMore,
            string? nextCursor)
        {
            this.HasMore = hasMore;
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponsePagination" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponsePagination()
        {
        }

    }
}