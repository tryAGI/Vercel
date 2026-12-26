
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListObservabilityMetricsResponseMetric
    {
        /// <summary>
        /// Metric identifier accepted by the `metric` field of a query.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Whether Vercel provides the metric or the team reports it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListObservabilityMetricsResponseMetricKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListObservabilityMetricsResponseMetricKind Kind { get; set; }

        /// <summary>
        /// What the metric measures.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Unit of the underlying metric, before aggregation or normalization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Unit { get; set; }

        /// <summary>
        /// Calculations supported by this metric.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Aggregations { get; set; }

        /// <summary>
        /// Fields available for grouping and filtering. For custom metrics, this list combines built-in dimensions with observed attribute keys. The `/attributes` endpoint lists only the keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Dimensions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricsResponseMetric" /> class.
        /// </summary>
        /// <param name="id">
        /// Metric identifier accepted by the `metric` field of a query.
        /// </param>
        /// <param name="kind">
        /// Whether Vercel provides the metric or the team reports it.
        /// </param>
        /// <param name="description">
        /// What the metric measures.
        /// </param>
        /// <param name="unit">
        /// Unit of the underlying metric, before aggregation or normalization.
        /// </param>
        /// <param name="aggregations">
        /// Calculations supported by this metric.
        /// </param>
        /// <param name="dimensions">
        /// Fields available for grouping and filtering. For custom metrics, this list combines built-in dimensions with observed attribute keys. The `/attributes` endpoint lists only the keys.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListObservabilityMetricsResponseMetric(
            string id,
            global::Vercel.ListObservabilityMetricsResponseMetricKind kind,
            string description,
            string unit,
            global::System.Collections.Generic.IList<string> aggregations,
            global::System.Collections.Generic.IList<string> dimensions)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Kind = kind;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Unit = unit ?? throw new global::System.ArgumentNullException(nameof(unit));
            this.Aggregations = aggregations ?? throw new global::System.ArgumentNullException(nameof(aggregations));
            this.Dimensions = dimensions ?? throw new global::System.ArgumentNullException(nameof(dimensions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricsResponseMetric" /> class.
        /// </summary>
        public ListObservabilityMetricsResponseMetric()
        {
        }

    }
}