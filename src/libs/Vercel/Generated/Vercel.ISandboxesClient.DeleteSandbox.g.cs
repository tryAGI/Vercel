#nullable enable

namespace Vercel
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Delete a sandbox<br/>
        /// Deletes a sandbox by name and stops its running session. With synchronous deletion enabled, the response waits for the session to stop and release any attached drives, which can increase response latency. When the config item is already missing, the returned sandbox uses stored metadata and defaults. Config fields may be stale.
        /// </summary>
        /// <param name="name">
        /// The sandbox name to delete.<br/>
        /// Example: my-sandbox
        /// </param>
        /// <param name="projectId">
        /// The project ID that owns the named sandbox. When provided, takes precedence over OIDC project context.
        /// </param>
        /// <param name="deleteOrphanSnapshots">
        /// When true, snapshots of the deleted sandbox that are not referenced by any other sandbox are also deleted asynchronously. Defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.DeleteSandboxResponse> DeleteSandboxAsync(
            string name,
            string? projectId = default,
            bool? deleteOrphanSnapshots = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a sandbox<br/>
        /// Deletes a sandbox by name and stops its running session. With synchronous deletion enabled, the response waits for the session to stop and release any attached drives, which can increase response latency. When the config item is already missing, the returned sandbox uses stored metadata and defaults. Config fields may be stale.
        /// </summary>
        /// <param name="name">
        /// The sandbox name to delete.<br/>
        /// Example: my-sandbox
        /// </param>
        /// <param name="projectId">
        /// The project ID that owns the named sandbox. When provided, takes precedence over OIDC project context.
        /// </param>
        /// <param name="deleteOrphanSnapshots">
        /// When true, snapshots of the deleted sandbox that are not referenced by any other sandbox are also deleted asynchronously. Defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.DeleteSandboxResponse>> DeleteSandboxAsResponseAsync(
            string name,
            string? projectId = default,
            bool? deleteOrphanSnapshots = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}