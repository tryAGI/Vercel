#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// List drive files<br/>
        /// Lists a directory of a drive at a ref, a page at a time, in a stable order: a directory comes right before its contents. Symlinks are not followed. At `head`, it can lag the drive by up to about a minute, pages can come from different versions of the drive, and the `Drive-Revision` header gives the revision that the page read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the directory. Defaults to the root.<br/>
        /// Default Value: /<br/>
        /// Example: /data
        /// </param>
        /// <param name="recursive">
        /// Whether to list the contents of subdirectories too.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Maximum number of entries to return.<br/>
        /// Default Value: 1000
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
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
        global::System.Threading.Tasks.Task<global::Vercel.ListDriveFsFilesResponse> ListDriveFsFilesAsync(
            string name,
            string? projectId = default,
            string? @ref = default,
            string? path = default,
            bool? recursive = default,
            int? limit = default,
            string? cursor = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List drive files<br/>
        /// Lists a directory of a drive at a ref, a page at a time, in a stable order: a directory comes right before its contents. Symlinks are not followed. At `head`, it can lag the drive by up to about a minute, pages can come from different versions of the drive, and the `Drive-Revision` header gives the revision that the page read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the directory. Defaults to the root.<br/>
        /// Default Value: /<br/>
        /// Example: /data
        /// </param>
        /// <param name="recursive">
        /// Whether to list the contents of subdirectories too.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Maximum number of entries to return.<br/>
        /// Default Value: 1000
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListDriveFsFilesResponse>> ListDriveFsFilesAsResponseAsync(
            string name,
            string? projectId = default,
            string? @ref = default,
            string? path = default,
            bool? recursive = default,
            int? limit = default,
            string? cursor = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}