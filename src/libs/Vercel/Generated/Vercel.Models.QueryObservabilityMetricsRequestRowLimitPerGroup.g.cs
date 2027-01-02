
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Limits sorted summary rows per group before `rowLimit`. Requires `orderBy`, one event and the same grouping across metrics.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestRowLimitPerGroup
    {
        /// <summary>
        /// Dimensions that define the groups to limit independently. Must include some but not all `groupBy` dimensions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("by")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> By { get; set; }

        /// <summary>
        /// Maximum rows per group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Limit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestRowLimitPerGroup" /> class.
        /// </summary>
        /// <param name="by">
        /// Dimensions that define the groups to limit independently. Must include some but not all `groupBy` dimensions.
        /// </param>
        /// <param name="limit">
        /// Maximum rows per group.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestRowLimitPerGroup(
            global::System.Collections.Generic.IList<string> by,
            double limit)
        {
            this.By = by ?? throw new global::System.ArgumentNullException(nameof(by));
            this.Limit = limit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestRowLimitPerGroup" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestRowLimitPerGroup()
        {
        }

    }
}