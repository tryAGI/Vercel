#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Reject Page Integrity Inventory Item<br/>
        /// Reject a Page Integrity inventory item (script or header). For headers, reject moves the hash into `rejectedHashes` and deletes the embedded pending observation entry in one atomic header-row mutation.
        /// </summary>
        /// <param name="projectId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedcac7986213d4bb13> RejectPageIntegrityItemAsync(
            string projectId,

            global::Vercel.OneOf<global::Vercel.RejectPageIntegrityItemRequestVariant1, global::Vercel.RejectPageIntegrityItemRequestVariant2, global::Vercel.RejectPageIntegrityItemRequestVariant3> request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reject Page Integrity Inventory Item<br/>
        /// Reject a Page Integrity inventory item (script or header). For headers, reject moves the hash into `rejectedHashes` and deletes the embedded pending observation entry in one atomic header-row mutation.
        /// </summary>
        /// <param name="projectId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedcac7986213d4bb13>> RejectPageIntegrityItemAsResponseAsync(
            string projectId,

            global::Vercel.OneOf<global::Vercel.RejectPageIntegrityItemRequestVariant1, global::Vercel.RejectPageIntegrityItemRequestVariant2, global::Vercel.RejectPageIntegrityItemRequestVariant3> request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reject Page Integrity Inventory Item<br/>
        /// Reject a Page Integrity inventory item (script or header). For headers, reject moves the hash into `rejectedHashes` and deletes the embedded pending observation entry in one atomic header-row mutation.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedcac7986213d4bb13> RejectPageIntegrityItemAsync(
            string projectId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}