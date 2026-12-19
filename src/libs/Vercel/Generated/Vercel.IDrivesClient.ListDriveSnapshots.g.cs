#nullable enable

namespace Vercel
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// List drive snapshots<br/>
        /// Retrieves a paginated list of snapshots from the given drive.
        /// </summary>
        /// <param name="driveName">
        /// Name of the source drive.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name associated with the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="limit">
        /// Maximum number of snapshots to return in the response. Used for pagination.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
        /// </param>
        /// <param name="sortBy">
        /// Field to sort snapshots by.<br/>
        /// Default Value: name
        /// </param>
        /// <param name="sortOrder">
        /// Sort direction for results.<br/>
        /// Default Value: desc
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
        global::System.Threading.Tasks.Task<global::Vercel.ListDriveSnapshotsResponse> ListDriveSnapshotsAsync(
            string driveName,
            string? projectId = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.ListDriveSnapshotsSortBy? sortBy = default,
            global::Vercel.ListDriveSnapshotsSortOrder? sortOrder = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List drive snapshots<br/>
        /// Retrieves a paginated list of snapshots from the given drive.
        /// </summary>
        /// <param name="driveName">
        /// Name of the source drive.<br/>
        /// Example: workspace
        /// </param>
        /// <param name="projectId">
        /// The project ID or name associated with the drive. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="limit">
        /// Maximum number of snapshots to return in the response. Used for pagination.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
        /// </param>
        /// <param name="sortBy">
        /// Field to sort snapshots by.<br/>
        /// Default Value: name
        /// </param>
        /// <param name="sortOrder">
        /// Sort direction for results.<br/>
        /// Default Value: desc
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListDriveSnapshotsResponse>> ListDriveSnapshotsAsResponseAsync(
            string driveName,
            string? projectId = default,
            int? limit = default,
            string? cursor = default,
            global::Vercel.ListDriveSnapshotsSortBy? sortBy = default,
            global::Vercel.ListDriveSnapshotsSortOrder? sortOrder = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}