#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// List custom metric attributes<br/>
        /// Returns the attribute keys recently observed for a custom metric. `GET /v1/observability/metrics/schema` already includes these keys in `dimensions` for grouping and filtering. This endpoint searches just the attribute keys.<br/>
        /// For example, a `checkout.latency` metric might have `region`, `plan` and `paymentMethod` attributes. Results are paginated and include keys, not values.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="search">
        /// Example: plan
        /// </param>
        /// <param name="activeSince"></param>
        /// <param name="limit">
        /// Default Value: 100<br/>
        /// Example: 5
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="metric">
        /// Example: checkout.latency
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ListObservabilityMetricAttributesResponse> ListObservabilityMetricAttributesAsync(
            string teamId,
            string metric,
            global::System.Collections.Generic.IList<string>? projectId = default,
            string? search = default,
            global::System.DateTime? activeSince = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List custom metric attributes<br/>
        /// Returns the attribute keys recently observed for a custom metric. `GET /v1/observability/metrics/schema` already includes these keys in `dimensions` for grouping and filtering. This endpoint searches just the attribute keys.<br/>
        /// For example, a `checkout.latency` metric might have `region`, `plan` and `paymentMethod` attributes. Results are paginated and include keys, not values.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="search">
        /// Example: plan
        /// </param>
        /// <param name="activeSince"></param>
        /// <param name="limit">
        /// Default Value: 100<br/>
        /// Example: 5
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="metric">
        /// Example: checkout.latency
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListObservabilityMetricAttributesResponse>> ListObservabilityMetricAttributesAsResponseAsync(
            string teamId,
            string metric,
            global::System.Collections.Generic.IList<string>? projectId = default,
            string? search = default,
            global::System.DateTime? activeSince = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}