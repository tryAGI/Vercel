
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponse
    {
        /// <summary>
        /// Data points per group and time bucket, only for bucketed queries. In complete, fully covered buckets, gaps in `count` and `sum` use zero unless normalized to percentages. Undefined percentiles remain null. Empty buckets that are incomplete or overlap excluded intervals can contain nulls.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("series")]
        public global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseSerie>? Series { get; set; }

        /// <summary>
        /// Aggregated values per group over the full time range, independent of the buckets. An ungrouped count with no matches returns `summary: []`, even when `series` contains zero-filled buckets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseSummaryItem> Summary { get; set; }

        /// <summary>
        /// Pagination for summaries without `seriesSelection`. Sorting, per-group limits and percent normalization prevent cursor paging.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public global::Vercel.QueryObservabilityMetricsResponsePagination? Pagination { get; set; }

        /// <summary>
        /// Unique identifier for this query, used for troubleshooting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string QueryId { get; set; }

        /// <summary>
        /// Information about the outputs, data sources and time range covered by the query.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("meta")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsResponseMeta Meta { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponse" /> class.
        /// </summary>
        /// <param name="summary">
        /// Aggregated values per group over the full time range, independent of the buckets. An ungrouped count with no matches returns `summary: []`, even when `series` contains zero-filled buckets.
        /// </param>
        /// <param name="queryId">
        /// Unique identifier for this query, used for troubleshooting.
        /// </param>
        /// <param name="meta">
        /// Information about the outputs, data sources and time range covered by the query.
        /// </param>
        /// <param name="series">
        /// Data points per group and time bucket, only for bucketed queries. In complete, fully covered buckets, gaps in `count` and `sum` use zero unless normalized to percentages. Undefined percentiles remain null. Empty buckets that are incomplete or overlap excluded intervals can contain nulls.
        /// </param>
        /// <param name="pagination">
        /// Pagination for summaries without `seriesSelection`. Sorting, per-group limits and percent normalization prevent cursor paging.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponse(
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseSummaryItem> summary,
            string queryId,
            global::Vercel.QueryObservabilityMetricsResponseMeta meta,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseSerie>? series,
            global::Vercel.QueryObservabilityMetricsResponsePagination? pagination)
        {
            this.Series = series;
            this.Summary = summary ?? throw new global::System.ArgumentNullException(nameof(summary));
            this.Pagination = pagination;
            this.QueryId = queryId ?? throw new global::System.ArgumentNullException(nameof(queryId));
            this.Meta = meta ?? throw new global::System.ArgumentNullException(nameof(meta));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponse" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponse()
        {
        }

    }
}