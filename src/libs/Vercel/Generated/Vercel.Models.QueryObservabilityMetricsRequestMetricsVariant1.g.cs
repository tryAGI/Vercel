
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestMetricsVariant1
    {
        /// <summary>
        /// Catalog ID of the metric to aggregate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Calculation applied to the matching observations. Supported aggregations depend on the metric. For built-in `vercel.*.count` metrics, use `count`, not `sum` (`count` returns the total). For `*_count` and numeric measure metrics, `count` counts rows and `sum` sums values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestMetricsVariant1AggregationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Aggregation Aggregation { get; set; }

        /// <summary>
        /// Converts a count or sum to a per-second rate. Incompatible with `normalize` and `calendarBucket`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("per")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestMetricsVariant1PerJsonConverter))]
        public global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Per? Per { get; set; }

        /// <summary>
        /// Expresses each group as a percentage of the total, separately for each time bucket. Available for count or sum without `per`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalize")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestMetricsVariant1NormalizeJsonConverter))]
        public global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Normalize? Normalize { get; set; }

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
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestMetricsVariant1" /> class.
        /// </summary>
        /// <param name="metric">
        /// Catalog ID of the metric to aggregate.
        /// </param>
        /// <param name="aggregation">
        /// Calculation applied to the matching observations. Supported aggregations depend on the metric. For built-in `vercel.*.count` metrics, use `count`, not `sum` (`count` returns the total). For `*_count` and numeric measure metrics, `count` counts rows and `sum` sums values.
        /// </param>
        /// <param name="per">
        /// Converts a count or sum to a per-second rate. Incompatible with `normalize` and `calendarBucket`.
        /// </param>
        /// <param name="normalize">
        /// Expresses each group as a percentage of the total, separately for each time bucket. Available for count or sum without `per`.
        /// </param>
        /// <param name="filter">
        /// KQL expression that further filters events for this metric only.<br/>
        /// Example: httpStatus &gt;= 500 and httpStatus &lt; 600
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestMetricsVariant1(
            string metric,
            global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Aggregation aggregation,
            global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Per? per,
            global::Vercel.QueryObservabilityMetricsRequestMetricsVariant1Normalize? normalize,
            string? filter)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Aggregation = aggregation;
            this.Per = per;
            this.Normalize = normalize;
            this.Filter = filter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestMetricsVariant1" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestMetricsVariant1()
        {
        }

    }
}