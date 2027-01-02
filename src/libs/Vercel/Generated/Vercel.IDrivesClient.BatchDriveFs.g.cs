#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Change drive files in a batch<br/>
        /// Runs writes, removals, renames and directory creations on a drive in order. With `flush`, it flushes the drive after the last op and returns its revision. A batch is not atomic: it stops at the first op that fails, and the ops before it stay pending without the batch flushing them. A drive can also flush on its own, which can save part of a batch. In the error, `opIndex` is the index of the op that failed. `appliedOps`, when set, is the number of ops known to have been applied. `revision` is set when the flush finished before the error. A 429 `rate_limit_exceeded` means that no op ran; a 503 `throttled` means that the drive got too busy after an op ran, so check `appliedOps` before you send the rest again.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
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
        global::System.Threading.Tasks.Task<global::Vercel.BatchDriveFsResponse> BatchDriveFsAsync(
            string name,

            global::Vercel.BatchDriveFsRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Change drive files in a batch<br/>
        /// Runs writes, removals, renames and directory creations on a drive in order. With `flush`, it flushes the drive after the last op and returns its revision. A batch is not atomic: it stops at the first op that fails, and the ops before it stay pending without the batch flushing them. A drive can also flush on its own, which can save part of a batch. In the error, `opIndex` is the index of the op that failed. `appliedOps`, when set, is the number of ops known to have been applied. `revision` is set when the flush finished before the error. A 429 `rate_limit_exceeded` means that no op ran; a 503 `throttled` means that the drive got too busy after an op ran, so check `appliedOps` before you send the rest again.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.BatchDriveFsResponse>> BatchDriveFsAsResponseAsync(
            string name,

            global::Vercel.BatchDriveFsRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Change drive files in a batch<br/>
        /// Runs writes, removals, renames and directory creations on a drive in order. With `flush`, it flushes the drive after the last op and returns its revision. A batch is not atomic: it stops at the first op that fails, and the ops before it stay pending without the batch flushing them. A drive can also flush on its own, which can save part of a batch. In the error, `opIndex` is the index of the op that failed. `appliedOps`, when set, is the number of ops known to have been applied. `revision` is set when the flush finished before the error. A 429 `rate_limit_exceeded` means that no op ran; a 503 `throttled` means that the drive got too busy after an op ran, so check `appliedOps` before you send the rest again.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="ops">
        /// The changes to run in order, up to 50.
        /// </param>
        /// <param name="ifRevision">
        /// Runs the batch only if the drive is at this revision and has no writes that are not flushed when the batch starts.<br/>
        /// Example: flush_abc123
        /// </param>
        /// <param name="flush">
        /// Whether to flush the drive after the last op and return its revision.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.BatchDriveFsResponse> BatchDriveFsAsync(
            string name,
            global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.BatchDriveFsRequestOpVariant1, global::Vercel.BatchDriveFsRequestOpVariant2, global::Vercel.BatchDriveFsRequestOpVariant3, global::Vercel.BatchDriveFsRequestOpVariant4>> ops,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            string? ifRevision = default,
            bool? flush = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}