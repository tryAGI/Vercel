#nullable enable

namespace Vercel
{
    public partial interface IPerimetersClient
    {
        /// <summary>
        /// Delete a perimeter<br/>
        /// Deletes a perimeter owned by the authenticated team. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
        /// </summary>
        /// <param name="perimeterId">
        /// The perimeter ID.
        /// </param>
        /// <param name="previousVersion">
        /// The version that must still be current for this mutation.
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
        global::System.Threading.Tasks.Task DeletePerimeterAsync(
            string perimeterId,
            int previousVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a perimeter<br/>
        /// Deletes a perimeter owned by the authenticated team. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
        /// </summary>
        /// <param name="perimeterId">
        /// The perimeter ID.
        /// </param>
        /// <param name="previousVersion">
        /// The version that must still be current for this mutation.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse> DeletePerimeterAsResponseAsync(
            string perimeterId,
            int previousVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}