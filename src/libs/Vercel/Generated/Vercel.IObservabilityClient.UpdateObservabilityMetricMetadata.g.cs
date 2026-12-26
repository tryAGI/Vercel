#nullable enable

namespace Vercel
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// Set custom metric metadata<br/>
        /// Creates or replaces the description and unit of a custom metric for the team without changing recorded observations. Omitting `description` removes the previous description. Requires permission to update Observability notebooks.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateObservabilityMetricMetadataResponse> UpdateObservabilityMetricMetadataAsync(
            string teamId,
            string metric,

            global::Vercel.UpdateObservabilityMetricMetadataRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set custom metric metadata<br/>
        /// Creates or replaces the description and unit of a custom metric for the team without changing recorded observations. Omitting `description` removes the previous description. Requires permission to update Observability notebooks.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.UpdateObservabilityMetricMetadataResponse>> UpdateObservabilityMetricMetadataAsResponseAsync(
            string teamId,
            string metric,

            global::Vercel.UpdateObservabilityMetricMetadataRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set custom metric metadata<br/>
        /// Creates or replaces the description and unit of a custom metric for the team without changing recorded observations. Omitting `description` removes the previous description. Requires permission to update Observability notebooks.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="metric"></param>
        /// <param name="description">
        /// Explanation of what the metric measures. Omitting this field clears the stored description. Text must contain 1–500 characters after trimming.
        /// </param>
        /// <param name="unit">
        /// Unit used to display metric values. Changing the unit does not convert existing observations.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateObservabilityMetricMetadataResponse> UpdateObservabilityMetricMetadataAsync(
            string teamId,
            string metric,
            global::Vercel.UpdateObservabilityMetricMetadataRequestUnit unit,
            string? description = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}