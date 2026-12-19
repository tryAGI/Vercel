#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// List Page Integrity Inventory Items<br/>
        /// List Page Integrity inventory items (scripts and headers) for a project. The optional `environment` query param (`production` | `preview`) filters script and connect-src items by their sticky seen-in flags; header items carry no environment flags and are always returned.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="kind"></param>
        /// <param name="status"></param>
        /// <param name="environment"></param>
        /// <param name="approvalScope"></param>
        /// <param name="q"></param>
        /// <param name="approvalRuleKey"></param>
        /// <param name="limit"></param>
        /// <param name="cursor"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc3a2daf0d8a1d745>, global::Vercel.ListPageIntegrityItemsResponse2>> ListPageIntegrityItemsAsync(
            string projectId,
            global::Vercel.ListPageIntegrityItemsKind? kind = default,
            string? status = default,
            global::Vercel.ListPageIntegrityItemsEnvironment? environment = default,
            global::Vercel.ListPageIntegrityItemsApprovalScope? approvalScope = default,
            string? q = default,
            string? approvalRuleKey = default,
            int? limit = default,
            string? cursor = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Page Integrity Inventory Items<br/>
        /// List Page Integrity inventory items (scripts and headers) for a project. The optional `environment` query param (`production` | `preview`) filters script and connect-src items by their sticky seen-in flags; header items carry no environment flags and are always returned.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="kind"></param>
        /// <param name="status"></param>
        /// <param name="environment"></param>
        /// <param name="approvalScope"></param>
        /// <param name="q"></param>
        /// <param name="approvalRuleKey"></param>
        /// <param name="limit"></param>
        /// <param name="cursor"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc3a2daf0d8a1d745>, global::Vercel.ListPageIntegrityItemsResponse2>>> ListPageIntegrityItemsAsResponseAsync(
            string projectId,
            global::Vercel.ListPageIntegrityItemsKind? kind = default,
            string? status = default,
            global::Vercel.ListPageIntegrityItemsEnvironment? environment = default,
            global::Vercel.ListPageIntegrityItemsApprovalScope? approvalScope = default,
            string? q = default,
            string? approvalRuleKey = default,
            int? limit = default,
            string? cursor = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}