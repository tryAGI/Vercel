
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestSeriesSelectionRankByItem
    {
        /// <summary>
        /// Metric alias whose full-window value determines rank. Formula aliases are not supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Descending selects the largest values first. Ascending selects the smallest.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirectionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection Direction { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestSeriesSelectionRankByItem" /> class.
        /// </summary>
        /// <param name="metric">
        /// Metric alias whose full-window value determines rank. Formula aliases are not supported.
        /// </param>
        /// <param name="direction">
        /// Descending selects the largest values first. Ascending selects the smallest.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestSeriesSelectionRankByItem(
            string metric,
            global::Vercel.QueryObservabilityMetricsRequestSeriesSelectionRankByItemDirection direction)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Direction = direction;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestSeriesSelectionRankByItem" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestSeriesSelectionRankByItem()
        {
        }

    }
}