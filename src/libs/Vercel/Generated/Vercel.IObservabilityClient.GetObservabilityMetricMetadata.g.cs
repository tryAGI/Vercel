#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// Get custom metric metadata<br/>
        /// Returns the description and unit configured for a custom metric across the team. A null `metadata` field means no metadata is configured, not that the metric is unknown. Requires permission to read Observability data.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.GetObservabilityMetricMetadataResponse> GetObservabilityMetricMetadataAsync(
            string teamId,
            string metric,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get custom metric metadata<br/>
        /// Returns the description and unit configured for a custom metric across the team. A null `metadata` field means no metadata is configured, not that the metric is unknown. Requires permission to read Observability data.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.GetObservabilityMetricMetadataResponse>> GetObservabilityMetricMetadataAsResponseAsync(
            string teamId,
            string metric,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}