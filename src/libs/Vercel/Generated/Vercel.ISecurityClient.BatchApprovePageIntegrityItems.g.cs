#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Batch Approve Page Integrity Inventory Items<br/>
        /// Approve multiple Page Integrity inventory items of a single kind with one shared justification. Items are processed best-effort: `results` is index-aligned with the request's `items`, and each entry is either the per-item success payload or an `error`. The computed CSP source is recomputed once at the end instead of per item.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedf2659ea868418639> BatchApprovePageIntegrityItemsAsync(
            string projectId,

            global::Vercel.OneOf<global::Vercel.BatchApprovePageIntegrityItemsRequestVariant1, global::Vercel.BatchApprovePageIntegrityItemsRequestVariant2, global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3> request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Batch Approve Page Integrity Inventory Items<br/>
        /// Approve multiple Page Integrity inventory items of a single kind with one shared justification. Items are processed best-effort: `results` is index-aligned with the request's `items`, and each entry is either the per-item success payload or an `error`. The computed CSP source is recomputed once at the end instead of per item.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedf2659ea868418639>> BatchApprovePageIntegrityItemsAsResponseAsync(
            string projectId,

            global::Vercel.OneOf<global::Vercel.BatchApprovePageIntegrityItemsRequestVariant1, global::Vercel.BatchApprovePageIntegrityItemsRequestVariant2, global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3> request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Batch Approve Page Integrity Inventory Items<br/>
        /// Approve multiple Page Integrity inventory items of a single kind with one shared justification. Items are processed best-effort: `results` is index-aligned with the request's `items`, and each entry is either the per-item success payload or an `error`. The computed CSP source is recomputed once at the end instead of per item.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedf2659ea868418639> BatchApprovePageIntegrityItemsAsync(
            string projectId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}