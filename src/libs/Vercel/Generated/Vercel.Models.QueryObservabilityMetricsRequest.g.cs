
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequest
    {
        /// <summary>
        /// Duration of each time bucket in seconds, aligned to the Unix epoch. Mutually exclusive with `calendarBucket`.<br/>
        /// Example: 300
        /// </summary>
        /// <example>300</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucketSeconds")]
        public double? BucketSeconds { get; set; }

        /// <summary>
        /// Groups observations into calendar intervals in a specified time zone. Incompatible with `bucketSeconds` and `per: "second"`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calendarBucket")]
        public global::Vercel.QueryObservabilityMetricsRequestCalendarBucket? CalendarBucket { get; set; }

        /// <summary>
        /// Dimensions that split results into a row or series per distinct combination. Unsupported dimensions may be ignored per metric, leaving nulls or totals.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupBy")]
        public global::System.Collections.Generic.IList<string>? GroupBy { get; set; }

        /// <summary>
        /// KQL expression that filters events for all metrics. Fields must be shared by all metrics. Values containing colons require quotes.<br/>
        /// Example: requestHostname:"app.example.com:443"
        /// </summary>
        /// <example>requestHostname:"app.example.com:443"</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Metrics to calculate, keyed by aliases used in the response. Metric and formula aliases must be unique and match `^[A-Za-z_][A-Za-z0-9_]{0,63}$`. Grouped dimensions, `timestamp`, `__series_remainder` and Object prototype names are reserved.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Metrics { get; set; }

        /// <summary>
        /// Calculated outputs keyed by alias. Each expression combines numbers and aliases using `+`, `-`, `*`, `/` and parentheses. Missing inputs or division by zero yield null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("formulas")]
        public global::System.Collections.Generic.Dictionary<string, string>? Formulas { get; set; }

        /// <summary>
        /// Metric and formula aliases to return in each row. Defaults to all aliases.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputs")]
        public global::System.Collections.Generic.IList<string>? Outputs { get; set; }

        /// <summary>
        /// Maximum summary rows per page (default 1,000), not bytes scanned. Unavailable with buckets or `seriesSelection`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rowLimit")]
        public double? RowLimit { get; set; }

        /// <summary>
        /// Sort order for summary rows before applying row limits. Unavailable with buckets, `cursor` or `seriesSelection`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orderBy")]
        public global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsRequestOrderByItem>? OrderBy { get; set; }

        /// <summary>
        /// Limits sorted summary rows per group before `rowLimit`. Requires `orderBy`, one event and the same grouping across metrics.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rowLimitPerGroup")]
        public global::Vercel.QueryObservabilityMetricsRequestRowLimitPerGroup? RowLimitPerGroup { get; set; }

        /// <summary>
        /// Selects the top or bottom groups over the full range, not per bucket. Requires one event and a shared `groupBy`. Incompatible with row limits, `orderBy` and `cursor`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seriesSelection")]
        public global::Vercel.QueryObservabilityMetricsRequestSeriesSelection? SeriesSelection { get; set; }

        /// <summary>
        /// Team and optional projects whose data the query includes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestScope Scope { get; set; }

        /// <summary>
        /// Time window for all metrics. Bucket alignment expands the window to whole buckets, including for the summary. Duration and lookback normally allow up to 92 days (90 for custom metrics only), subject to product and plan limits. Without Observability Plus, function and middleware queries must start within the last 30 minutes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestTimeRange TimeRange { get; set; }

        /// <summary>
        /// Opaque `pagination.nextCursor` for the next page of a grouped, single-event summary. Only `rowLimit` may change between pages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequest" /> class.
        /// </summary>
        /// <param name="metrics">
        /// Metrics to calculate, keyed by aliases used in the response. Metric and formula aliases must be unique and match `^[A-Za-z_][A-Za-z0-9_]{0,63}$`. Grouped dimensions, `timestamp`, `__series_remainder` and Object prototype names are reserved.
        /// </param>
        /// <param name="scope">
        /// Team and optional projects whose data the query includes.
        /// </param>
        /// <param name="timeRange">
        /// Time window for all metrics. Bucket alignment expands the window to whole buckets, including for the summary. Duration and lookback normally allow up to 92 days (90 for custom metrics only), subject to product and plan limits. Without Observability Plus, function and middleware queries must start within the last 30 minutes.
        /// </param>
        /// <param name="bucketSeconds">
        /// Duration of each time bucket in seconds, aligned to the Unix epoch. Mutually exclusive with `calendarBucket`.<br/>
        /// Example: 300
        /// </param>
        /// <param name="calendarBucket">
        /// Groups observations into calendar intervals in a specified time zone. Incompatible with `bucketSeconds` and `per: "second"`.
        /// </param>
        /// <param name="groupBy">
        /// Dimensions that split results into a row or series per distinct combination. Unsupported dimensions may be ignored per metric, leaving nulls or totals.
        /// </param>
        /// <param name="filter">
        /// KQL expression that filters events for all metrics. Fields must be shared by all metrics. Values containing colons require quotes.<br/>
        /// Example: requestHostname:"app.example.com:443"
        /// </param>
        /// <param name="formulas">
        /// Calculated outputs keyed by alias. Each expression combines numbers and aliases using `+`, `-`, `*`, `/` and parentheses. Missing inputs or division by zero yield null.
        /// </param>
        /// <param name="outputs">
        /// Metric and formula aliases to return in each row. Defaults to all aliases.
        /// </param>
        /// <param name="rowLimit">
        /// Maximum summary rows per page (default 1,000), not bytes scanned. Unavailable with buckets or `seriesSelection`.
        /// </param>
        /// <param name="orderBy">
        /// Sort order for summary rows before applying row limits. Unavailable with buckets, `cursor` or `seriesSelection`.
        /// </param>
        /// <param name="rowLimitPerGroup">
        /// Limits sorted summary rows per group before `rowLimit`. Requires `orderBy`, one event and the same grouping across metrics.
        /// </param>
        /// <param name="seriesSelection">
        /// Selects the top or bottom groups over the full range, not per bucket. Requires one event and a shared `groupBy`. Incompatible with row limits, `orderBy` and `cursor`.
        /// </param>
        /// <param name="cursor">
        /// Opaque `pagination.nextCursor` for the next page of a grouped, single-event summary. Only `rowLimit` may change between pages.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequest(
            object metrics,
            global::Vercel.QueryObservabilityMetricsRequestScope scope,
            global::Vercel.QueryObservabilityMetricsRequestTimeRange timeRange,
            double? bucketSeconds,
            global::Vercel.QueryObservabilityMetricsRequestCalendarBucket? calendarBucket,
            global::System.Collections.Generic.IList<string>? groupBy,
            string? filter,
            global::System.Collections.Generic.Dictionary<string, string>? formulas,
            global::System.Collections.Generic.IList<string>? outputs,
            double? rowLimit,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsRequestOrderByItem>? orderBy,
            global::Vercel.QueryObservabilityMetricsRequestRowLimitPerGroup? rowLimitPerGroup,
            global::Vercel.QueryObservabilityMetricsRequestSeriesSelection? seriesSelection,
            string? cursor)
        {
            this.BucketSeconds = bucketSeconds;
            this.CalendarBucket = calendarBucket;
            this.GroupBy = groupBy;
            this.Filter = filter;
            this.Metrics = metrics ?? throw new global::System.ArgumentNullException(nameof(metrics));
            this.Formulas = formulas;
            this.Outputs = outputs;
            this.RowLimit = rowLimit;
            this.OrderBy = orderBy;
            this.RowLimitPerGroup = rowLimitPerGroup;
            this.SeriesSelection = seriesSelection;
            this.Scope = scope ?? throw new global::System.ArgumentNullException(nameof(scope));
            this.TimeRange = timeRange ?? throw new global::System.ArgumentNullException(nameof(timeRange));
            this.Cursor = cursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequest" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequest()
        {
        }

    }
}