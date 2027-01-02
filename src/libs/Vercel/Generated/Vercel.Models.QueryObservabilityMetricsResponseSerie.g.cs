
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponseSerie
    {
        /// <summary>
        /// Start of the time bucket in UTC.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Timestamp { get; set; }

        /// <summary>
        /// Dimension values keyed by the names used in `groupBy`, including the requested spelling of custom attributes. Values are strings or null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string?> Dimensions { get; set; }

        /// <summary>
        /// Metric and formula results keyed by alias. A count or sum can be zero when no observations match that metric in a group. A null value means the result is unavailable or undefined.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double?> Values { get; set; }

        /// <summary>
        /// True for the row that combines groups outside the selection. Null dimensions alone do not identify this row.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isRemainder")]
        public bool? IsRemainder { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseSerie" /> class.
        /// </summary>
        /// <param name="timestamp">
        /// Start of the time bucket in UTC.
        /// </param>
        /// <param name="dimensions">
        /// Dimension values keyed by the names used in `groupBy`, including the requested spelling of custom attributes. Values are strings or null.
        /// </param>
        /// <param name="values">
        /// Metric and formula results keyed by alias. A count or sum can be zero when no observations match that metric in a group. A null value means the result is unavailable or undefined.
        /// </param>
        /// <param name="isRemainder">
        /// True for the row that combines groups outside the selection. Null dimensions alone do not identify this row.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponseSerie(
            global::System.DateTime timestamp,
            global::System.Collections.Generic.Dictionary<string, string?> dimensions,
            global::System.Collections.Generic.Dictionary<string, double?> values,
            bool? isRemainder)
        {
            this.Timestamp = timestamp;
            this.Dimensions = dimensions ?? throw new global::System.ArgumentNullException(nameof(dimensions));
            this.Values = values ?? throw new global::System.ArgumentNullException(nameof(values));
            this.IsRemainder = isRemainder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseSerie" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponseSerie()
        {
        }

    }
}