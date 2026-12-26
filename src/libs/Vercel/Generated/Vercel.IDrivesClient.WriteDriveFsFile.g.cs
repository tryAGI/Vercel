#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Write a drive file<br/>
        /// Writes a file on the head of a drive with the request body as its content, up to 3.5 MiB. It replaces a file or symlink at the path and creates missing parents. The write stays pending until the drive is flushed. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="mode">
        /// Permission bits in octal, such as `644` or `0755`. A new file gets `644` without it, and a replaced file keeps its own.<br/>
        /// Example: 644
        /// </param>
        /// <param name="ifRevision">
        /// Writes only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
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
        global::System.Threading.Tasks.Task<string> WriteDriveFsFileAsync(
            string name,
            string path,

            byte[] request,
            string? projectId = default,
            string? mode = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Write a drive file<br/>
        /// Writes a file on the head of a drive with the request body as its content, up to 3.5 MiB. It replaces a file or symlink at the path and creates missing parents. The write stays pending until the drive is flushed. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="mode">
        /// Permission bits in octal, such as `644` or `0755`. A new file gets `644` without it, and a replaced file keeps its own.<br/>
        /// Example: 644
        /// </param>
        /// <param name="ifRevision">
        /// Writes only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<string>> WriteDriveFsFileAsResponseAsync(
            string name,
            string path,

            byte[] request,
            string? projectId = default,
            string? mode = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Write a drive file<br/>
        /// Writes a file on the head of a drive with the request body as its content, up to 3.5 MiB. It replaces a file or symlink at the path and creates missing parents. The write stays pending until the drive is flushed. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the file from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="mode">
        /// Permission bits in octal, such as `644` or `0755`. A new file gets `644` without it, and a replaced file keeps its own.<br/>
        /// Example: 644
        /// </param>
        /// <param name="ifRevision">
        /// Writes only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> WriteDriveFsFileAsync(
            string name,
            string path,

            global::System.ReadOnlyMemory<byte> request,
            string? projectId = default,
            string? mode = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}