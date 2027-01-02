
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestOrderByItem
    {
        /// <summary>
        /// Alias whose values determine the sort order. Formula aliases are supported only without `rowLimitPerGroup`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Ascending or descending order of the summary values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestOrderByItemDirectionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestOrderByItemDirection Direction { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestOrderByItem" /> class.
        /// </summary>
        /// <param name="metric">
        /// Alias whose values determine the sort order. Formula aliases are supported only without `rowLimitPerGroup`.
        /// </param>
        /// <param name="direction">
        /// Ascending or descending order of the summary values.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestOrderByItem(
            string metric,
            global::Vercel.QueryObservabilityMetricsRequestOrderByItemDirection direction)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Direction = direction;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestOrderByItem" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestOrderByItem()
        {
        }

    }
}