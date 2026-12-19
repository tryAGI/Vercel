#nullable enable

namespace Vercel
{
    public partial interface INetworkingClient
    {
        /// <summary>
        /// List Secure Compute network PrivateLink endpoints<br/>
        /// Lists the PrivateLink endpoints of a dedicated Secure Compute network.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::Vercel.PrivateLinkNetworkEndpoint>> ListPrivateLinkNetworkEndpointsAsync(
            string networkId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Secure Compute network PrivateLink endpoints<br/>
        /// Lists the PrivateLink endpoints of a dedicated Secure Compute network.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::Vercel.PrivateLinkNetworkEndpoint>>> ListPrivateLinkNetworkEndpointsAsResponseAsync(
            string networkId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}