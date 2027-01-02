
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponseMetaSource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Event { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsResponseMetaSourceKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsResponseMetaSourceKind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampled")]
        public bool? Sampled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("statistics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsResponseMetaSourceStatistics Statistics { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMetaSource" /> class.
        /// </summary>
        /// <param name="event"></param>
        /// <param name="kind"></param>
        /// <param name="statistics"></param>
        /// <param name="sampled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponseMetaSource(
            string @event,
            global::Vercel.QueryObservabilityMetricsResponseMetaSourceKind kind,
            global::Vercel.QueryObservabilityMetricsResponseMetaSourceStatistics statistics,
            bool? sampled)
        {
            this.Event = @event ?? throw new global::System.ArgumentNullException(nameof(@event));
            this.Kind = kind;
            this.Sampled = sampled;
            this.Statistics = statistics ?? throw new global::System.ArgumentNullException(nameof(statistics));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMetaSource" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponseMetaSource()
        {
        }

    }
}