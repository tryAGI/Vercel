
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseMetaOutputsVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaOutputsVariant1KindJsonConverter))]
        public global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metric { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaOutputsVariant1AggregationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation Aggregation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("per")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaOutputsVariant1PerJsonConverter))]
        public global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Per? Per { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalize")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaOutputsVariant1NormalizeJsonConverter))]
        public global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Normalize? Normalize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Unit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Source Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaOutputsVariant1" /> class.
        /// </summary>
        /// <param name="metric"></param>
        /// <param name="aggregation"></param>
        /// <param name="unit"></param>
        /// <param name="source"></param>
        /// <param name="kind"></param>
        /// <param name="per"></param>
        /// <param name="normalize"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseMetaOutputsVariant1(
            string metric,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Aggregation aggregation,
            string unit,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Source source,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Kind kind,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Per? per,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant1Normalize? normalize)
        {
            this.Kind = kind;
            this.Metric = metric ?? throw new global::System.ArgumentNullException(nameof(metric));
            this.Aggregation = aggregation;
            this.Per = per;
            this.Normalize = normalize;
            this.Unit = unit ?? throw new global::System.ArgumentNullException(nameof(unit));
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaOutputsVariant1" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseMetaOutputsVariant1()
        {
        }

    }
}