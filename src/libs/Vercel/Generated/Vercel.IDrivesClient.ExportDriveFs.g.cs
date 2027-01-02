#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Export drive files<br/>
        /// Exports a path of a drive, or the whole drive, as a tar archive taken from a new snapshot of the drive, named by the `Drive-Snapshot` header. With `since`, the archive has only the changes since an earlier export. Flush the drive first to include pending writes. Only the 10 newest export snapshots of a drive are kept, plus the one of `since`.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path of the file or directory to export. Names in the archive are relative to it. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="since">
        /// The `Drive-Snapshot` of an earlier export of the drive. The archive then has only the changes since that export, and an empty `.wh.&lt;name&gt;` entry for each removed entry.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="expiration">
        /// The number of milliseconds after which the export snapshot will expire and be deleted. Use 0 for no expiration. Defaults to 30 days. A later export that uses the snapshot as `since` restarts its expiration. The newest export snapshot of a drive is never deleted for expiring, and only the 10 newest are kept either way.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="format">
        /// The archive format. Only `tar`, the default, is supported.<br/>
        /// Example: tar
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
        global::System.Threading.Tasks.Task<byte[]> ExportDriveFsAsync(
            string name,
            string? projectId = default,
            string? path = default,
            string? since = default,
            object? expiration = default,
            string? format = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export drive files<br/>
        /// Exports a path of a drive, or the whole drive, as a tar archive taken from a new snapshot of the drive, named by the `Drive-Snapshot` header. With `since`, the archive has only the changes since an earlier export. Flush the drive first to include pending writes. Only the 10 newest export snapshots of a drive are kept, plus the one of `since`.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path of the file or directory to export. Names in the archive are relative to it. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="since">
        /// The `Drive-Snapshot` of an earlier export of the drive. The archive then has only the changes since that export, and an empty `.wh.&lt;name&gt;` entry for each removed entry.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="expiration">
        /// The number of milliseconds after which the export snapshot will expire and be deleted. Use 0 for no expiration. Defaults to 30 days. A later export that uses the snapshot as `since` restarts its expiration. The newest export snapshot of a drive is never deleted for expiring, and only the 10 newest are kept either way.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="format">
        /// The archive format. Only `tar`, the default, is supported.<br/>
        /// Example: tar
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
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ExportDriveFsAsStreamAsync(
            string name,
            string? projectId = default,
            string? path = default,
            string? since = default,
            object? expiration = default,
            string? format = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export drive files<br/>
        /// Exports a path of a drive, or the whole drive, as a tar archive taken from a new snapshot of the drive, named by the `Drive-Snapshot` header. With `since`, the archive has only the changes since an earlier export. Flush the drive first to include pending writes. Only the 10 newest export snapshots of a drive are kept, plus the one of `since`.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path of the file or directory to export. Names in the archive are relative to it. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="since">
        /// The `Drive-Snapshot` of an earlier export of the drive. The archive then has only the changes since that export, and an empty `.wh.&lt;name&gt;` entry for each removed entry.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="expiration">
        /// The number of milliseconds after which the export snapshot will expire and be deleted. Use 0 for no expiration. Defaults to 30 days. A later export that uses the snapshot as `since` restarts its expiration. The newest export snapshot of a drive is never deleted for expiring, and only the 10 newest are kept either way.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="format">
        /// The archive format. Only `tar`, the default, is supported.<br/>
        /// Example: tar
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::System.IO.Stream>> ExportDriveFsAsStreamAsResponseAsync(
            string name,
            string? projectId = default,
            string? path = default,
            string? since = default,
            object? expiration = default,
            string? format = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export drive files<br/>
        /// Exports a path of a drive, or the whole drive, as a tar archive taken from a new snapshot of the drive, named by the `Drive-Snapshot` header. With `since`, the archive has only the changes since an earlier export. Flush the drive first to include pending writes. Only the 10 newest export snapshots of a drive are kept, plus the one of `since`.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path of the file or directory to export. Names in the archive are relative to it. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="since">
        /// The `Drive-Snapshot` of an earlier export of the drive. The archive then has only the changes since that export, and an empty `.wh.&lt;name&gt;` entry for each removed entry.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="expiration">
        /// The number of milliseconds after which the export snapshot will expire and be deleted. Use 0 for no expiration. Defaults to 30 days. A later export that uses the snapshot as `since` restarts its expiration. The newest export snapshot of a drive is never deleted for expiring, and only the 10 newest are kept either way.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="format">
        /// The archive format. Only `tar`, the default, is supported.<br/>
        /// Example: tar
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ExportDriveFsWriteToAsync(
            string name,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? projectId = default,
            string? path = default,
            string? since = default,
            object? expiration = default,
            string? format = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export drive files<br/>
        /// Exports a path of a drive, or the whole drive, as a tar archive taken from a new snapshot of the drive, named by the `Drive-Snapshot` header. With `since`, the archive has only the changes since an earlier export. Flush the drive first to include pending writes. Only the 10 newest export snapshots of a drive are kept, plus the one of `since`.
        /// </summary>
        /// <param name="name">
        /// The drive name.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name of the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="path">
        /// Absolute path of the file or directory to export. Names in the archive are relative to it. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="since">
        /// The `Drive-Snapshot` of an earlier export of the drive. The archive then has only the changes since that export, and an empty `.wh.&lt;name&gt;` entry for each removed entry.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="expiration">
        /// The number of milliseconds after which the export snapshot will expire and be deleted. Use 0 for no expiration. Defaults to 30 days. A later export that uses the snapshot as `since` restarts its expiration. The newest export snapshot of a drive is never deleted for expiring, and only the 10 newest are kept either way.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="format">
        /// The archive format. Only `tar`, the default, is supported.<br/>
        /// Example: tar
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<byte[]>> ExportDriveFsAsResponseAsync(
            string name,
            string? projectId = default,
            string? path = default,
            string? since = default,
            object? expiration = default,
            string? format = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}