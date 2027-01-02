#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Rename a drive file<br/>
        /// Renames a path on the head of a drive as rename(2) does, and creates the missing parents of `to`. A symlink is renamed itself. The rename stays pending until the drive is flushed.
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
        global::System.Threading.Tasks.Task<string> RenameDriveFsFileAsync(
            string name,

            global::Vercel.RenameDriveFsFileRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename a drive file<br/>
        /// Renames a path on the head of a drive as rename(2) does, and creates the missing parents of `to`. A symlink is renamed itself. The rename stays pending until the drive is flushed.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<string>> RenameDriveFsFileAsResponseAsync(
            string name,

            global::Vercel.RenameDriveFsFileRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename a drive file<br/>
        /// Renames a path on the head of a drive as rename(2) does, and creates the missing parents of `to`. A symlink is renamed itself. The rename stays pending until the drive is flushed.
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
        /// <param name="from">
        /// Absolute path to rename, from the root of the drive.<br/>
        /// Example: /data/draft.csv
        /// </param>
        /// <param name="to">
        /// New absolute path, from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="ifRevision">
        /// Renames only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RenameDriveFsFileAsync(
            string name,
            string from,
            string to,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            string? ifRevision = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}