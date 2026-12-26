
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestMetricsVariant3
    {
        /// <summary>
        /// Catalog ID of the metric to aggregate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Counts distinct tuples (`unique`) or tuples seen exactly once (`singleton`, only on supported Web Analytics metrics).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestMetricsVariant3AggregationJsonConverter))]
        public global::Vercel.QueryObservabilityMetricsRequestMetricsVariant3Aggregation Aggregation { get; set; }

        /// <summary>
        /// Fields whose combined values identify a distinct tuple, independently of `groupBy`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Dimensions { get; set; }

        /// <summary>
        /// KQL expression that further filters events for this metric only.<br/>
        /// Example: httpStatus &gt;= 500 and httpStatus &lt; 600
        /// </summary>
        /// <example>httpStatus &gt;= 500 and httpStatus &lt; 600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestMetricsVariant3" /> class.
        /// </summary>
        /// <param name="metric">
        /// Catalog ID of the metric to aggregate.
        /// </param>
        /// <param name="dimensions">
        /// Fields whose combined values identify a distinct tuple, independently of `groupBy`.
        /// </param>
        /// <param name="aggregation">
        /// Counts distinct tuples (`unique`) or tuples seen exactly once (`singleton`, only on supported Web Analytics metrics).
        /// </param>
        /// <param name="filter">
        /// KQL expression that further filters events for this metric only.<br/>
        /// Example: httpStatus &gt;= 500 and httpStatus &lt; 600
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestMetricsVariant3(
            string metric,
            global::System.Collections.Generic.IList<string> dimensions,
            global::Vercel.QueryObservabilityMetricsRequestMetricsVariant3Aggregation aggregation,
            string? filter)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Aggregation = aggregation;
            this.Dimensions = dimensions ?? throw new global::System.ArgumentNullException(nameof(dimensions));
            this.Filter = filter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestMetricsVariant3" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestMetricsVariant3()
        {
        }

    }
}