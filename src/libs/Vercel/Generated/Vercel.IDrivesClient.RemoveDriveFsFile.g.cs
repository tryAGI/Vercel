#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Remove a drive file<br/>
        /// Removes a file, symlink or directory from the head of a drive, never what a symlink points to. A directory that is not empty needs `recursive`. The removal stays pending until the drive is flushed.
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
        global::System.Threading.Tasks.Task<string> RemoveDriveFsFileAsync(
            string name,

            global::Vercel.RemoveDriveFsFileRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove a drive file<br/>
        /// Removes a file, symlink or directory from the head of a drive, never what a symlink points to. A directory that is not empty needs `recursive`. The removal stays pending until the drive is flushed.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<string>> RemoveDriveFsFileAsResponseAsync(
            string name,

            global::Vercel.RemoveDriveFsFileRequest request,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove a drive file<br/>
        /// Removes a file, symlink or directory from the head of a drive, never what a symlink points to. A directory that is not empty needs `recursive`. The removal stays pending until the drive is flushed.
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
        /// <param name="path">
        /// Absolute path to remove from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="recursive">
        /// Whether to remove a directory with its contents.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="ifRevision">
        /// Removes the path only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RemoveDriveFsFileAsync(
            string name,
            string path,
            string? projectId = default,
            string? teamId = default,
            string? slug = default,
            bool? recursive = default,
            string? ifRevision = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}