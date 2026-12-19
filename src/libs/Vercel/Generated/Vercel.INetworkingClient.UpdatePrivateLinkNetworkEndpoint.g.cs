#nullable enable

namespace Vercel
{
    public partial interface INetworkingClient
    {
        /// <summary>
        /// Update a Secure Compute network PrivateLink endpoint<br/>
        /// Updates a PrivateLink endpoint of a dedicated Secure Compute network. The name can only be changed while the endpoint is `pending-acceptance`, `available` or `rejected`, and private DNS only while it is `available`. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
        /// </param>
        /// <param name="endpointId">
        /// The unique identifier of the PrivateLink endpoint.<br/>
        /// Example: plne_a1b2c3d4e5f6g7h8
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PrivateLinkNetworkEndpoint> UpdatePrivateLinkNetworkEndpointAsync(
            string networkId,
            string endpointId,

            global::Vercel.UpdatePrivateLinkNetworkEndpointRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Secure Compute network PrivateLink endpoint<br/>
        /// Updates a PrivateLink endpoint of a dedicated Secure Compute network. The name can only be changed while the endpoint is `pending-acceptance`, `available` or `rejected`, and private DNS only while it is `available`. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
        /// </param>
        /// <param name="endpointId">
        /// The unique identifier of the PrivateLink endpoint.<br/>
        /// Example: plne_a1b2c3d4e5f6g7h8
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PrivateLinkNetworkEndpoint>> UpdatePrivateLinkNetworkEndpointAsResponseAsync(
            string networkId,
            string endpointId,

            global::Vercel.UpdatePrivateLinkNetworkEndpointRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Secure Compute network PrivateLink endpoint<br/>
        /// Updates a PrivateLink endpoint of a dedicated Secure Compute network. The name can only be changed while the endpoint is `pending-acceptance`, `available` or `rejected`, and private DNS only while it is `available`. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
        /// </param>
        /// <param name="endpointId">
        /// The unique identifier of the PrivateLink endpoint.<br/>
        /// Example: plne_a1b2c3d4e5f6g7h8
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="name">
        /// A new name for the PrivateLink endpoint. When omitted, the current name is kept.<br/>
        /// Example: payments-db
        /// </param>
        /// <param name="enablePrivateDns">
        /// When `true`, resolves the endpoint service through its private DNS names. When `false`, disables them. Only allowed while the endpoint is `available`. At least one of `name` or `enablePrivateDns` must be provided.<br/>
        /// Example: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PrivateLinkNetworkEndpoint> UpdatePrivateLinkNetworkEndpointAsync(
            string networkId,
            string endpointId,
            string? teamId = default,
            string? slug = default,
            string? name = default,
            bool? enablePrivateDns = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}