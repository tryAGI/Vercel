
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Information about the outputs, data sources and time range covered by the query.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsResponseMeta
    {
        /// <summary>
        /// Metadata for each output alias, including the unit for a metric or the inputs for a formula.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Outputs { get; set; }

        /// <summary>
        /// Data sources used to calculate the results. A sampled source can produce estimates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaSource> Sources { get; set; }

        /// <summary>
        /// Query duration and the number of rows and bytes read across all sources.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("statistics")]
        public global::Vercel.QueryObservabilityMetricsResponseMetaStatistics? Statistics { get; set; }

        /// <summary>
        /// IDs and names of projects identified by `projectId` or `reportingProjectId` in the result rows. Omitted if no names resolve. Grouping by `projectId` gives a project breakdown. Filtering by `scope.projectIds` alone does not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projects")]
        public global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaProject>? Projects { get; set; }

        /// <summary>
        /// Periods within the query window excluded from the results by access restrictions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excludedIntervals")]
        public global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaExcludedInterval>? ExcludedIntervals { get; set; }

        /// <summary>
        /// Time range used to calculate the results after alignment to bucket boundaries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effectiveTimeRange")]
        public global::Vercel.QueryObservabilityMetricsResponseMetaEffectiveTimeRange? EffectiveTimeRange { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMeta" /> class.
        /// </summary>
        /// <param name="outputs">
        /// Metadata for each output alias, including the unit for a metric or the inputs for a formula.
        /// </param>
        /// <param name="sources">
        /// Data sources used to calculate the results. A sampled source can produce estimates.
        /// </param>
        /// <param name="statistics">
        /// Query duration and the number of rows and bytes read across all sources.
        /// </param>
        /// <param name="projects">
        /// IDs and names of projects identified by `projectId` or `reportingProjectId` in the result rows. Omitted if no names resolve. Grouping by `projectId` gives a project breakdown. Filtering by `scope.projectIds` alone does not.
        /// </param>
        /// <param name="excludedIntervals">
        /// Periods within the query window excluded from the results by access restrictions.
        /// </param>
        /// <param name="effectiveTimeRange">
        /// Time range used to calculate the results after alignment to bucket boundaries.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsResponseMeta(
            object outputs,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaSource> sources,
            global::Vercel.QueryObservabilityMetricsResponseMetaStatistics? statistics,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaProject>? projects,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsResponseMetaExcludedInterval>? excludedIntervals,
            global::Vercel.QueryObservabilityMetricsResponseMetaEffectiveTimeRange? effectiveTimeRange)
        {
            this.Outputs = outputs ?? throw new global::System.ArgumentNullException(nameof(outputs));
            this.Sources = sources ?? throw new global::System.ArgumentNullException(nameof(sources));
            this.Statistics = statistics;
            this.Projects = projects;
            this.ExcludedIntervals = excludedIntervals;
            this.EffectiveTimeRange = effectiveTimeRange;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsResponseMeta" /> class.
        /// </summary>
        public QueryObservabilityMetricsResponseMeta()
        {
        }

    }
}