#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// List Suggested Script Approval Patterns<br/>
        /// Suggest tightly-scoped script approval patterns from the full inventory.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="url"></param>
        /// <param name="limit"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ListSuggestedScriptApprovalPatternsResponse> ListSuggestedScriptApprovalPatternsAsync(
            string projectId,
            string? url = default,
            int? limit = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Suggested Script Approval Patterns<br/>
        /// Suggest tightly-scoped script approval patterns from the full inventory.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="url"></param>
        /// <param name="limit"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListSuggestedScriptApprovalPatternsResponse>> ListSuggestedScriptApprovalPatternsAsResponseAsync(
            string projectId,
            string? url = default,
            int? limit = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}