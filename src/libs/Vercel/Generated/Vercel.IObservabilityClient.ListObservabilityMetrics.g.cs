#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// List metrics<br/>
        /// Returns the system metrics available to a team and the custom metrics recently observed for its projects.<br/>
        /// Each metric includes its identifier, description, unit, supported aggregations and dimensions for use with `POST /v1/observability/metrics`. Query access is checked separately.<br/>
        /// Results are paginated and searchable by metric ID or system metric description. Project and activity filters apply only to custom metrics. A custom metric can have historical data but no activity in the default 24-hour window. An earlier `activeSince` includes older activity.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="search">
        /// Example: vercel.cdn_request.count
        /// </param>
        /// <param name="activeSince"></param>
        /// <param name="limit">
        /// Default Value: 250<br/>
        /// Example: 5
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="kind">
        /// Default Value: all<br/>
        /// Example: system
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ListObservabilityMetricsResponse> ListObservabilityMetricsAsync(
            string teamId,
            global::System.Collections.Generic.IList<string>? projectId = default,
            string? search = default,
            global::System.DateTime? activeSince = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.ListObservabilityMetricsKind? kind = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List metrics<br/>
        /// Returns the system metrics available to a team and the custom metrics recently observed for its projects.<br/>
        /// Each metric includes its identifier, description, unit, supported aggregations and dimensions for use with `POST /v1/observability/metrics`. Query access is checked separately.<br/>
        /// Results are paginated and searchable by metric ID or system metric description. Project and activity filters apply only to custom metrics. A custom metric can have historical data but no activity in the default 24-hour window. An earlier `activeSince` includes older activity.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="search">
        /// Example: vercel.cdn_request.count
        /// </param>
        /// <param name="activeSince"></param>
        /// <param name="limit">
        /// Default Value: 250<br/>
        /// Example: 5
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="kind">
        /// Default Value: all<br/>
        /// Example: system
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListObservabilityMetricsResponse>> ListObservabilityMetricsAsResponseAsync(
            string teamId,
            global::System.Collections.Generic.IList<string>? projectId = default,
            string? search = default,
            global::System.DateTime? activeSince = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.ListObservabilityMetricsKind? kind = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}