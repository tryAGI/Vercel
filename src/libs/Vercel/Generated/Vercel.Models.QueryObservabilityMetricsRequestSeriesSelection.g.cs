
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Selects the top or bottom groups over the full range, not per bucket. Requires one event and a shared `groupBy`. Incompatible with row limits, `orderBy` and `cursor`.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestSeriesSelection
    {
        /// <summary>
        /// Maximum number of selected groups, excluding the optional remainder.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Limit { get; set; }

        /// <summary>
        /// How groups are selected. Exact ranking is the default. Approximate ranking uses less memory but may select different groups and cannot include a remainder.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestSeriesSelectionModeJsonConverter))]
        public global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionMode? Mode { get; set; }

        /// <summary>
        /// Combines unselected groups into one additional group marked `isRemainder`. Required for selection without a bucket.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainder")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestSeriesSelectionRemainderJsonConverter))]
        public global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRemainder? Remainder { get; set; }

        /// <summary>
        /// Ranking criteria in priority order. Each metric alias can appear only once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rankBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRankByItem> RankBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestSeriesSelection" /> class.
        /// </summary>
        /// <param name="limit">
        /// Maximum number of selected groups, excluding the optional remainder.
        /// </param>
        /// <param name="rankBy">
        /// Ranking criteria in priority order. Each metric alias can appear only once.
        /// </param>
        /// <param name="mode">
        /// How groups are selected. Exact ranking is the default. Approximate ranking uses less memory but may select different groups and cannot include a remainder.
        /// </param>
        /// <param name="remainder">
        /// Combines unselected groups into one additional group marked `isRemainder`. Required for selection without a bucket.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestSeriesSelection(
            double limit,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRankByItem> rankBy,
            global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionMode? mode,
            global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRemainder? remainder)
        {
            this.Limit = limit;
            this.Mode = mode;
            this.Remainder = remainder;
            this.RankBy = rankBy ?? throw new global::System.ArgumentNullException(nameof(rankBy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestSeriesSelection" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestSeriesSelection()
        {
        }

    }
}