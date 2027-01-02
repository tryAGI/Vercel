#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// Delete custom metric metadata<br/>
        /// Removes the description and unit configured for a custom metric across all projects in the team. The metric and its recorded observations are not deleted. Requires permission to update Observability notebooks.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.DeleteObservabilityMetricMetadataResponse> DeleteObservabilityMetricMetadataAsync(
            string teamId,
            string metric,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete custom metric metadata<br/>
        /// Removes the description and unit configured for a custom metric across all projects in the team. The metric and its recorded observations are not deleted. Requires permission to update Observability notebooks.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.DeleteObservabilityMetricMetadataResponse>> DeleteObservabilityMetricMetadataAsResponseAsync(
            string teamId,
            string metric,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}