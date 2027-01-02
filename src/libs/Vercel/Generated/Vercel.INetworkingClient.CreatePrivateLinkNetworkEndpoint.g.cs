#nullable enable

namespace Vercel
{
    public partial interface INetworkingClient
    {
        /// <summary>
        /// Create a Secure Compute network PrivateLink endpoint<br/>
        /// Creates a PrivateLink endpoint on a dedicated Secure Compute network. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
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
        global::System.Threading.Tasks.Task<global::Vercel.PrivateLinkNetworkEndpoint> CreatePrivateLinkNetworkEndpointAsync(
            string networkId,

            global::Vercel.CreatePrivateLinkNetworkEndpointRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Secure Compute network PrivateLink endpoint<br/>
        /// Creates a PrivateLink endpoint on a dedicated Secure Compute network. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PrivateLinkNetworkEndpoint>> CreatePrivateLinkNetworkEndpointAsResponseAsync(
            string networkId,

            global::Vercel.CreatePrivateLinkNetworkEndpointRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Secure Compute network PrivateLink endpoint<br/>
        /// Creates a PrivateLink endpoint on a dedicated Secure Compute network. Changes to endpoints of the same network are serialized. If another change holds them for too long, the request fails with `503 service_unavailable` and can be retried. If the change may have completed but the outcome is unknown, it fails with `409 uncertain_outcome`; read the endpoint before retrying.
        /// </summary>
        /// <param name="networkId">
        /// The unique identifier of the Secure Compute network.<br/>
        /// Example: uzrmorq7bn05z-fz
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="name">
        /// The name of the PrivateLink endpoint, used as its label in the Vercel dashboard.<br/>
        /// Example: payments-db
        /// </param>
        /// <param name="awsServiceName">
        /// The name of the AWS VPC endpoint service to connect to. When its AWS region differs from the network region, the service must allow cross-region access.<br/>
        /// Example: com.amazonaws.vpce.us-east-1.vpce-svc-0123456789abcdef0
        /// </param>
        /// <param name="enablePrivateDns">
        /// Whether to resolve the endpoint service through its private DNS names once the endpoint is available. Defaults to `false`.<br/>
        /// Example: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PrivateLinkNetworkEndpoint> CreatePrivateLinkNetworkEndpointAsync(
            string networkId,
            string name,
            string awsServiceName,
            string? teamId = default,
            string? slug = default,
            bool? enablePrivateDns = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}