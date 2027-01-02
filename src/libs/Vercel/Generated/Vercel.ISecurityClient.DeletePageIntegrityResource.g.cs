#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Delete Page Integrity Resource<br/>
        /// Delete a resource (script or header) from the Page Integrity inventory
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
        global::System.Threading.Tasks.Task<global::Vercel.OneOf<global::Vercel.DeletePageIntegrityResourceResponseVariant1, global::Vercel.DeletePageIntegrityResourceResponseVariant2, global::Vercel.DeletePageIntegrityResourceResponseVariant3>> DeletePageIntegrityResourceAsync(
            string projectId,

            global::Vercel.DeletePageIntegrityResourceRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Page Integrity Resource<br/>
        /// Delete a resource (script or header) from the Page Integrity inventory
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.OneOf<global::Vercel.DeletePageIntegrityResourceResponseVariant1, global::Vercel.DeletePageIntegrityResourceResponseVariant2, global::Vercel.DeletePageIntegrityResourceResponseVariant3>>> DeletePageIntegrityResourceAsResponseAsync(
            string projectId,

            global::Vercel.DeletePageIntegrityResourceRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Page Integrity Resource<br/>
        /// Delete a resource (script or header) from the Page Integrity inventory
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="type"></param>
        /// <param name="resourceUrl"></param>
        /// <param name="headerName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.OneOf<global::Vercel.DeletePageIntegrityResourceResponseVariant1, global::Vercel.DeletePageIntegrityResourceResponseVariant2, global::Vercel.DeletePageIntegrityResourceResponseVariant3>> DeletePageIntegrityResourceAsync(
            string projectId,
            global::Vercel.DeletePageIntegrityResourceRequestType type,
            string? teamId = default,
            string? slug = default,
            string? resourceUrl = default,
            string? headerName = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}