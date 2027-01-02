#nullable enable

namespace Vercel
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Update Organization Team Directory Sync Mode<br/>
        /// Select whether one Organization team's memberships are governed by the Organization's Directory Sync or by the team's own directory. When `organizations-dsync-exclusive` is on, a team that has its own directory connection can be moved to the Organization's Directory Sync only with `replaceLocalDirectory`. That removes the connection and keeps its members as manually managed members. Without it, the request fails with `local_directory_exists`. Before the Organization's Directory Sync starts syncing, organization mode takes effect once it does. While it is syncing, a change of the root team that would leave it without an owner or an Organization Admin is refused with `organization_lockout` unless `overrideLockout` is set. Moving a team back to `team` while the Organization's directory is syncing keeps the members that directory grants, as direct members. The response then still has `dsyncMode: organization` and adds `dsyncExitStartedAt`. The mode changes once those memberships are written. Until then, other mode changes are refused with `dsync_exit_in_progress`, and repeating the move to `team` resumes the work.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="targetTeamId"></param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PutOrganizationTeamDsyncResponse> PutOrganizationTeamDsyncAsync(
            string organizationId,
            string targetTeamId,

            global::Vercel.PutOrganizationTeamDsyncRequest request,
            string? slug = default,
            string? teamId = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organization Team Directory Sync Mode<br/>
        /// Select whether one Organization team's memberships are governed by the Organization's Directory Sync or by the team's own directory. When `organizations-dsync-exclusive` is on, a team that has its own directory connection can be moved to the Organization's Directory Sync only with `replaceLocalDirectory`. That removes the connection and keeps its members as manually managed members. Without it, the request fails with `local_directory_exists`. Before the Organization's Directory Sync starts syncing, organization mode takes effect once it does. While it is syncing, a change of the root team that would leave it without an owner or an Organization Admin is refused with `organization_lockout` unless `overrideLockout` is set. Moving a team back to `team` while the Organization's directory is syncing keeps the members that directory grants, as direct members. The response then still has `dsyncMode: organization` and adds `dsyncExitStartedAt`. The mode changes once those memberships are written. Until then, other mode changes are refused with `dsync_exit_in_progress`, and repeating the move to `team` resumes the work.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="targetTeamId"></param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PutOrganizationTeamDsyncResponse>> PutOrganizationTeamDsyncAsResponseAsync(
            string organizationId,
            string targetTeamId,

            global::Vercel.PutOrganizationTeamDsyncRequest request,
            string? slug = default,
            string? teamId = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organization Team Directory Sync Mode<br/>
        /// Select whether one Organization team's memberships are governed by the Organization's Directory Sync or by the team's own directory. When `organizations-dsync-exclusive` is on, a team that has its own directory connection can be moved to the Organization's Directory Sync only with `replaceLocalDirectory`. That removes the connection and keeps its members as manually managed members. Without it, the request fails with `local_directory_exists`. Before the Organization's Directory Sync starts syncing, organization mode takes effect once it does. While it is syncing, a change of the root team that would leave it without an owner or an Organization Admin is refused with `organization_lockout` unless `overrideLockout` is set. Moving a team back to `team` while the Organization's directory is syncing keeps the members that directory grants, as direct members. The response then still has `dsyncMode: organization` and adds `dsyncExitStartedAt`. The mode changes once those memberships are written. Until then, other mode changes are refused with `dsync_exit_in_progress`, and repeating the move to `team` resumes the work.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="targetTeamId"></param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="dsyncMode">
        /// Whether the Organization's Directory Sync or the team's own directory governs the team's memberships.
        /// </param>
        /// <param name="overrideLockout">
        /// Change the root team's mode even if it would leave it without an owner or an Organization Admin.
        /// </param>
        /// <param name="replaceLocalDirectory">
        /// Remove the team's own Directory Sync connection when moving it to the Organization's Directory Sync. Its members stay as manually managed members.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PutOrganizationTeamDsyncResponse> PutOrganizationTeamDsyncAsync(
            string organizationId,
            string targetTeamId,
            global::Vercel.PutOrganizationTeamDsyncRequestDsyncMode dsyncMode,
            string? slug = default,
            string? teamId = default,
            bool? overrideLockout = default,
            bool? replaceLocalDirectory = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}