
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Query duration and the number of rows and bytes read across all sources.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponseMetaStatistics
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("elapsedMs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ElapsedMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("databaseElapsedMs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DatabaseElapsedMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rowsRead")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RowsRead { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bytesRead")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double BytesRead { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMetaStatistics" /> class.
        /// </summary>
        /// <param name="elapsedMs"></param>
        /// <param name="databaseElapsedMs"></param>
        /// <param name="rowsRead"></param>
        /// <param name="bytesRead"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponseMetaStatistics(
            double elapsedMs,
            double databaseElapsedMs,
            double rowsRead,
            double bytesRead)
        {
            this.ElapsedMs = elapsedMs;
            this.DatabaseElapsedMs = databaseElapsedMs;
            this.RowsRead = rowsRead;
            this.BytesRead = bytesRead;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMetaStatistics" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponseMetaStatistics()
        {
        }

    }
}