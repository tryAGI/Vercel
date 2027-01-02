
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Time window for all metrics. Bucket alignment expands the window to whole buckets, including for the summary. Duration and lookback normally allow up to 92 days (90 for custom metrics only), subject to product and plan limits. Without Observability Plus, function and middleware queries must start within the last 30 minutes.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestTimeRange
    {
        /// <summary>
        /// Inclusive start, before `end`. RFC 3339 with at most millisecond precision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Start { get; set; }

        /// <summary>
        /// Exclusive end of the window. RFC 3339 with at most millisecond precision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestTimeRange" /> class.
        /// </summary>
        /// <param name="start">
        /// Inclusive start, before `end`. RFC 3339 with at most millisecond precision.
        /// </param>
        /// <param name="end">
        /// Exclusive end of the window. RFC 3339 with at most millisecond precision.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestTimeRange(
            global::System.DateTime start,
            global::System.DateTime end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestTimeRange" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestTimeRange()
        {
        }

    }
}