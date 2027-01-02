#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// List Suggested Connect-Src Patterns<br/>
        /// List suggested connect-src normalization patterns for a project's pending connections, with match counts. Without `url`, returns grouped winners (`count &gt;= 2`). With `url`, returns every selectable alternative for that connection.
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
        global::System.Threading.Tasks.Task<global::Vercel.ListSuggestedConnectSrcPatternsResponse> ListSuggestedConnectSrcPatternsAsync(
            string projectId,
            string? url = default,
            int? limit = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Suggested Connect-Src Patterns<br/>
        /// List suggested connect-src normalization patterns for a project's pending connections, with match counts. Without `url`, returns grouped winners (`count &gt;= 2`). With `url`, returns every selectable alternative for that connection.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListSuggestedConnectSrcPatternsResponse>> ListSuggestedConnectSrcPatternsAsResponseAsync(
            string projectId,
            string? url = default,
            int? limit = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}