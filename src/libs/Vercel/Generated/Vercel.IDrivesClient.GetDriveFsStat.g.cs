#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Get a drive file<br/>
        /// Describes a path on a drive at a ref. A symlink is described itself, not its target. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="ref">
        /// `head`, the default, or a drive snapshot ID.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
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
        global::System.Threading.Tasks.Task<global::Vercel.GetDriveFsStatResponse> GetDriveFsStatAsync(
            string name,
            string path,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a drive file<br/>
        /// Describes a path on a drive at a ref. A symlink is described itself, not its target. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="ref">
        /// `head`, the default, or a drive snapshot ID.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.GetDriveFsStatResponse>> GetDriveFsStatAsResponseAsync(
            string name,
            string path,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}