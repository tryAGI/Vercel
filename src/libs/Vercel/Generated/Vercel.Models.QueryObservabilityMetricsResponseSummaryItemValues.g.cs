
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Metric and formula results keyed by alias. A count or sum can be zero when no observations match that metric in a group. A null value means the result is unavailable or undefined.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponseSummaryItemValues
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}