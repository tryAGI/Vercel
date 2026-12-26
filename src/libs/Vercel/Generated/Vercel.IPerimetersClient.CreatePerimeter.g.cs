#nullable enable

namespace Vercel
{
    public partial interface IPerimetersClient
    {
        /// <summary>
        /// Create a perimeter<br/>
        /// Creates a perimeter for the authenticated team. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.Perimeter> CreatePerimeterAsync(

            global::Vercel.CreatePerimeterRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a perimeter<br/>
        /// Creates a perimeter for the authenticated team. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.Perimeter>> CreatePerimeterAsResponseAsync(

            global::Vercel.CreatePerimeterRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a perimeter<br/>
        /// Creates a perimeter for the authenticated team. This endpoint is in private beta. See the [Egress Firewall documentation](https://vercel.com/docs/vercel-firewall/egress-firewall) to learn more and request access.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="policy"></param>
        /// <param name="authorizedWorkloads"></param>
        /// <param name="defaultRoute"></param>
        /// <param name="routes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.Perimeter> CreatePerimeterAsync(
            global::Vercel.CreatePerimeterRequestMetadata metadata,
            global::Vercel.OneOf<global::Vercel.CreatePerimeterRequestDefaultRouteVariant1, global::Vercel.CreatePerimeterRequestDefaultRouteVariant2> defaultRoute,
            string? teamId = default,
            string? slug = default,
            object? policy = default,
            global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestAuthorizedWorkload>? authorizedWorkloads = default,
            global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestRoute>? routes = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}