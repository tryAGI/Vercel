#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// Query metrics<br/>
        /// Calculates one or more system or custom metrics over a time range for a team or selected projects.<br/>
        /// Queries can filter events using KQL, group results by dimensions and combine metrics using arithmetic formulas. For example, a query can calculate the percentage of function invocations that returned a server error, grouped by route.<br/>
        /// The response includes a summary for the full time range. Setting `bucketSeconds` or `calendarBucket` also returns a time series. Groups can be ranked by their values over the full range.<br/>
        /// When all metrics are custom, `groupBy` and KQL filters accept `plan`, `attributes.plan` and `attributes/'plan'` for the same key. Built-in and reserved names take precedence: `deploymentId` is a built-in dimension, while `attributes/'deploymentId'` is a custom attribute.<br/>
        /// See `GET /v1/observability/metrics/schema` for available metrics, aggregations and dimensions. Built-in dimension names are camelCase, such as `requestPath` and `httpStatus`.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.QueryObservabilityMetricsResponse> QueryObservabilityMetricsAsync(
            string teamId,

            global::Vercel.QueryObservabilityMetricsRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query metrics<br/>
        /// Calculates one or more system or custom metrics over a time range for a team or selected projects.<br/>
        /// Queries can filter events using KQL, group results by dimensions and combine metrics using arithmetic formulas. For example, a query can calculate the percentage of function invocations that returned a server error, grouped by route.<br/>
        /// The response includes a summary for the full time range. Setting `bucketSeconds` or `calendarBucket` also returns a time series. Groups can be ranked by their values over the full range.<br/>
        /// When all metrics are custom, `groupBy` and KQL filters accept `plan`, `attributes.plan` and `attributes/'plan'` for the same key. Built-in and reserved names take precedence: `deploymentId` is a built-in dimension, while `attributes/'deploymentId'` is a custom attribute.<br/>
        /// See `GET /v1/observability/metrics/schema` for available metrics, aggregations and dimensions. Built-in dimension names are camelCase, such as `requestPath` and `httpStatus`.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.QueryObservabilityMetricsResponse>> QueryObservabilityMetricsAsResponseAsync(
            string teamId,

            global::Vercel.QueryObservabilityMetricsRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query metrics<br/>
        /// Calculates one or more system or custom metrics over a time range for a team or selected projects.<br/>
        /// Queries can filter events using KQL, group results by dimensions and combine metrics using arithmetic formulas. For example, a query can calculate the percentage of function invocations that returned a server error, grouped by route.<br/>
        /// The response includes a summary for the full time range. Setting `bucketSeconds` or `calendarBucket` also returns a time series. Groups can be ranked by their values over the full range.<br/>
        /// When all metrics are custom, `groupBy` and KQL filters accept `plan`, `attributes.plan` and `attributes/'plan'` for the same key. Built-in and reserved names take precedence: `deploymentId` is a built-in dimension, while `attributes/'deploymentId'` is a custom attribute.<br/>
        /// See `GET /v1/observability/metrics/schema` for available metrics, aggregations and dimensions. Built-in dimension names are camelCase, such as `requestPath` and `httpStatus`.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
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
        /// <param name="metrics">
        /// Metrics to calculate, keyed by aliases used in the response. Metric and formula aliases must be unique and match `^[A-Za-z_][A-Za-z0-9_]{0,63}$`. Grouped dimensions, `timestamp`, `__series_remainder` and Object prototype names are reserved.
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
        /// <param name="scope">
        /// Team and optional projects whose data the query includes.
        /// </param>
        /// <param name="timeRange">
        /// Time window for all metrics. Bucket alignment expands the window to whole buckets, including for the summary. Duration and lookback normally allow up to 92 days (90 for custom metrics only), subject to product and plan limits. Without Observability Plus, function and middleware queries must start within the last 30 minutes.
        /// </param>
        /// <param name="cursor">
        /// Opaque `pagination.nextCursor` for the next page of a grouped, single-event summary. Only `rowLimit` may change between pages.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.QueryObservabilityMetricsResponse> QueryObservabilityMetricsAsync(
            string teamId,
            object metrics,
            global::Vercel.QueryObservabilityMetricsRequestScope scope,
            global::Vercel.QueryObservabilityMetricsRequestTimeRange timeRange,
            double? bucketSeconds = default,
            global::Vercel.QueryObservabilityMetricsRequestCalendarBucket? calendarBucket = default,
            global::System.Collections.Generic.IList<string>? groupBy = default,
            string? filter = default,
            global::System.Collections.Generic.Dictionary<string, string>? formulas = default,
            global::System.Collections.Generic.IList<string>? outputs = default,
            double? rowLimit = default,
            global::System.Collections.Generic.IList<global::Vercel.QueryObservabilityMetricsRequestOrderByItem>? orderBy = default,
            global::Vercel.QueryObservabilityMetricsRequestRowLimitPerGroup? rowLimitPerGroup = default,
            global::Vercel.QueryObservabilityMetricsRequestSeriesSelection? seriesSelection = default,
            string? cursor = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}