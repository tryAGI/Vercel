#nullable enable

namespace Vercel
{
    public partial interface IDrainsClient
    {
        /// <summary>
        /// Find a Drain by id<br/>
        /// Get the information for a specific Drain by passing the drain id in the URL. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeMetadata">
        /// Default Value: false
        /// </param>
        /// <param name="includeDeliveryStats">
        /// Include `deliveryStats` with the delivery health of the drain over the last 24 hours. Ignored for teams without drain delivery metrics.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeSecrets">
        /// Return the endpoint, header values and signing secret of the drain in clear. Needs permission to update drains, and never applies to the values of a drain connected to a Marketplace store.<br/>
        /// Default Value: false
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared460dfd8e68d49a58> GetDrainAsync(
            string id,
            bool? includeMetadata = default,
            bool? includeDeliveryStats = default,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Find a Drain by id<br/>
        /// Get the information for a specific Drain by passing the drain id in the URL. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeMetadata">
        /// Default Value: false
        /// </param>
        /// <param name="includeDeliveryStats">
        /// Include `deliveryStats` with the delivery health of the drain over the last 24 hours. Ignored for teams without drain delivery metrics.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeSecrets">
        /// Return the endpoint, header values and signing secret of the drain in clear. Needs permission to update drains, and never applies to the values of a drain connected to a Marketplace store.<br/>
        /// Default Value: false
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKShared460dfd8e68d49a58>> GetDrainAsResponseAsync(
            string id,
            bool? includeMetadata = default,
            bool? includeDeliveryStats = default,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}