
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Metrics to calculate, keyed by aliases used in the response. Metric and formula aliases must be unique and match `^[A-Za-z_][A-Za-z0-9_]{0,63}$`. Grouped dimensions, `timestamp`, `__series_remainder` and Object prototype names are reserved.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestMetrics
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}