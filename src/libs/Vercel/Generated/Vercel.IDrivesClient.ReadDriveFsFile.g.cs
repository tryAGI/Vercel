#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Read a drive file<br/>
        /// Reads a regular file of a drive at a ref. Symlinks that stay inside the drive are followed. Supports a single byte range with `Range`, and conditional requests with `If-None-Match` and `If-Range` at a snapshot. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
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
        global::System.Threading.Tasks.Task<byte[]> ReadDriveFsFileAsync(
            string name,
            string path,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read a drive file<br/>
        /// Reads a regular file of a drive at a ref. Symlinks that stay inside the drive are followed. Supports a single byte range with `Range`, and conditional requests with `If-None-Match` and `If-Range` at a snapshot. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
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
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ReadDriveFsFileAsStreamAsync(
            string name,
            string path,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read a drive file<br/>
        /// Reads a regular file of a drive at a ref. Symlinks that stay inside the drive are followed. Supports a single byte range with `Range`, and conditional requests with `If-None-Match` and `If-Range` at a snapshot. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
        /// Example: /data/report.csv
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::System.IO.Stream>> ReadDriveFsFileAsStreamAsResponseAsync(
            string name,
            string path,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read a drive file<br/>
        /// Reads a regular file of a drive at a ref. Symlinks that stay inside the drive are followed. Supports a single byte range with `Range`, and conditional requests with `If-None-Match` and `If-Range` at a snapshot. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
        /// Example: /data/report.csv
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
        global::System.Threading.Tasks.Task<long> ReadDriveFsFileWriteToAsync(
            string name,
            string path,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? projectId = default,
            string? @ref = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read a drive file<br/>
        /// Reads a regular file of a drive at a ref. Symlinks that stay inside the drive are followed. Supports a single byte range with `Range`, and conditional requests with `If-None-Match` and `If-Range` at a snapshot. At `head`, it can lag the drive by up to about a minute, and the `Drive-Revision` header gives the revision it read, to pass as `ifRevision`. A drive that was never flushed has no revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<byte[]>> ReadDriveFsFileAsResponseAsync(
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