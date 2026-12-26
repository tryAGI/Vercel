#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Import a tar archive into a drive<br/>
        /// Unpacks a tar archive, the request body, into a directory on the head of a drive, then flushes the drive and returns its revision, null when the drive has none. The directory is `path`, or the root of the drive, and is created when it is missing. The archive merges into what is there: it replaces files and symlinks, never directories. It takes directories, regular files, symlinks and hard links to files earlier in the archive, up to 1,000,000 entries and 64 GiB of file data. The drive saves the import as it goes, so other readers of the drive can see part of it before it ends. A failed import can leave part of the archive in the drive: `entriesApplied`, when set, counts the entries that landed. A long import can also be interrupted. Import the archive again in either case. The import fails with `request_timeout` when the body sends nothing for 30 seconds, or after 60 minutes. A 429 `rate_limit_exceeded` means that nothing changed. A 503 `throttled` means that the drive got too busy after the directory was created and before the archive was sent, so `entriesApplied` is 0. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the directory to unpack into. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="ifRevision">
        /// Imports only if the drive is at this revision and has no writes that are not flushed.<br/>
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
        global::System.Threading.Tasks.Task<global::Vercel.ImportDriveFsResponse> ImportDriveFsAsync(
            string name,

            byte[] request,
            string? projectId = default,
            string? path = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import a tar archive into a drive<br/>
        /// Unpacks a tar archive, the request body, into a directory on the head of a drive, then flushes the drive and returns its revision, null when the drive has none. The directory is `path`, or the root of the drive, and is created when it is missing. The archive merges into what is there: it replaces files and symlinks, never directories. It takes directories, regular files, symlinks and hard links to files earlier in the archive, up to 1,000,000 entries and 64 GiB of file data. The drive saves the import as it goes, so other readers of the drive can see part of it before it ends. A failed import can leave part of the archive in the drive: `entriesApplied`, when set, counts the entries that landed. A long import can also be interrupted. Import the archive again in either case. The import fails with `request_timeout` when the body sends nothing for 30 seconds, or after 60 minutes. A 429 `rate_limit_exceeded` means that nothing changed. A 503 `throttled` means that the drive got too busy after the directory was created and before the archive was sent, so `entriesApplied` is 0. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the directory to unpack into. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="ifRevision">
        /// Imports only if the drive is at this revision and has no writes that are not flushed.<br/>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ImportDriveFsResponse>> ImportDriveFsAsResponseAsync(
            string name,

            byte[] request,
            string? projectId = default,
            string? path = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import a tar archive into a drive<br/>
        /// Unpacks a tar archive, the request body, into a directory on the head of a drive, then flushes the drive and returns its revision, null when the drive has none. The directory is `path`, or the root of the drive, and is created when it is missing. The archive merges into what is there: it replaces files and symlinks, never directories. It takes directories, regular files, symlinks and hard links to files earlier in the archive, up to 1,000,000 entries and 64 GiB of file data. The drive saves the import as it goes, so other readers of the drive can see part of it before it ends. A failed import can leave part of the archive in the drive: `entriesApplied`, when set, counts the entries that landed. A long import can also be interrupted. Import the archive again in either case. The import fails with `request_timeout` when the body sends nothing for 30 seconds, or after 60 minutes. A 429 `rate_limit_exceeded` means that nothing changed. A 503 `throttled` means that the drive got too busy after the directory was created and before the archive was sent, so `entriesApplied` is 0. A `revision_conflict` error has `pending`, true when the drive has writes that are not flushed and false when it is at another revision.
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
        /// Absolute path of the directory to unpack into. Defaults to the root of the drive.<br/>
        /// Example: /workspace
        /// </param>
        /// <param name="ifRevision">
        /// Imports only if the drive is at this revision and has no writes that are not flushed.<br/>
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
        global::System.Threading.Tasks.Task<global::Vercel.ImportDriveFsResponse> ImportDriveFsAsync(
            string name,

            global::System.ReadOnlyMemory<byte> request,
            string? projectId = default,
            string? path = default,
            string? ifRevision = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}