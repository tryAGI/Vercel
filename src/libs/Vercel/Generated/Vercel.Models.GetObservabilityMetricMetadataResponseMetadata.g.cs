
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Team-wide metadata for the metric, or null if none is configured.
    /// </summary>
    public sealed partial class GetObservabilityMetricMetadataResponseMetadata
    {
        /// <summary>
        /// Name of the custom metric.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        /// Team-defined explanation of what the metric measures.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Display unit for the metric.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetObservabilityMetricMetadataResponseMetadataUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit Unit { get; set; }

        /// <summary>
        /// Time the metadata was first saved.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Time the metadata was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityMetricMetadataResponseMetadata" /> class.
        /// </summary>
        /// <param name="metric">
        /// Name of the custom metric.
        /// </param>
        /// <param name="unit">
        /// Display unit for the metric.
        /// </param>
        /// <param name="createdAt">
        /// Time the metadata was first saved.
        /// </param>
        /// <param name="updatedAt">
        /// Time the metadata was last updated.
        /// </param>
        /// <param name="description">
        /// Team-defined explanation of what the metric measures.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityMetricMetadataResponseMetadata(
            string metric,
            global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit unit,
            string createdAt,
            string updatedAt,
            string? description)
        {
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Description = description;
            this.Unit = unit;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityMetricMetadataResponseMetadata" /> class.
        /// </summary>
        public GetObservabilityMetricMetadataResponseMetadata()
        {
        }

    }
}