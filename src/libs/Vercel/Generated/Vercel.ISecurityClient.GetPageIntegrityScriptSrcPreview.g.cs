#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Preview Page Integrity Enforced CSP<br/>
        /// Preview the CSP directives Page Integrity would enforce for a project.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="mode"></param>
        /// <param name="newResourceBlockingPolicy"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.GetPageIntegrityScriptSrcPreviewResponse> GetPageIntegrityScriptSrcPreviewAsync(
            string projectId,
            global::Vercel.GetPageIntegrityScriptSrcPreviewMode? mode = default,
            global::Vercel.GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy? newResourceBlockingPolicy = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preview Page Integrity Enforced CSP<br/>
        /// Preview the CSP directives Page Integrity would enforce for a project.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="mode"></param>
        /// <param name="newResourceBlockingPolicy"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.GetPageIntegrityScriptSrcPreviewResponse>> GetPageIntegrityScriptSrcPreviewAsResponseAsync(
            string projectId,
            global::Vercel.GetPageIntegrityScriptSrcPreviewMode? mode = default,
            global::Vercel.GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy? newResourceBlockingPolicy = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}