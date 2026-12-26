#nullable enable

namespace Vercel
{
    public partial interface IPerimetersClient
    {
        /// <summary>
        /// Replace a perimeter<br/>
        /// Replaces the whole configuration of a perimeter. The body must include `policy` and `authorizedWorkloads`. Send `policy: null` or an empty `authorizedWorkloads` to store none. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.Perimeter> PutPerimeterAsync(
            string perimeterId,
            int previousVersion,

            global::Vercel.PutPerimeterRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace a perimeter<br/>
        /// Replaces the whole configuration of a perimeter. The body must include `policy` and `authorizedWorkloads`. Send `policy: null` or an empty `authorizedWorkloads` to store none. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.Perimeter>> PutPerimeterAsResponseAsync(
            string perimeterId,
            int previousVersion,

            global::Vercel.PutPerimeterRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace a perimeter<br/>
        /// Replaces the whole configuration of a perimeter. The body must include `policy` and `authorizedWorkloads`. Send `policy: null` or an empty `authorizedWorkloads` to store none. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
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
        /// <param name="policy">
        /// `null` stores the perimeter without a policy.
        /// </param>
        /// <param name="authorizedWorkloads">
        /// An empty array authorizes no workloads.
        /// </param>
        /// <param name="defaultRoute"></param>
        /// <param name="routes"></param>
        /// <param name="description">
        /// A description of the change.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.Perimeter> PutPerimeterAsync(
            string perimeterId,
            int previousVersion,
            global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestAuthorizedWorkload> authorizedWorkloads,
            global::Vercel.OneOf<global::Vercel.PutPerimeterRequestDefaultRouteVariant1, global::Vercel.PutPerimeterRequestDefaultRouteVariant2> defaultRoute,
            string? teamId = default,
            string? slug = default,
            object? policy = default,
            global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestRoute>? routes = default,
            string? description = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}