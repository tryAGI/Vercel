#nullable enable

namespace Vercel
{
    public partial interface ITeamsClient
    {
        /// <summary>
        /// Update a Team Member<br/>
        /// Update the membership of a Team Member on the Team specified by `teamId`, such as changing the _role_ of the member, or confirming a request to join the Team for an unconfirmed member. For members managed by team or organization Directory Sync, team roles and direct team permissions are read-only. Changes return `directory_sync_enabled` or `organization_directory_managed`, respectively. You can still update eligible project roles and local access groups, including groups that grant v0 access. The authenticated user must be an `OWNER` of the Team. An update that would leave the Team's organization without an organization admin is refused. Once an organization no longer reads organization roles from its billing Team, a change to `OrgAdmin` or `OrgViewer` there is refused with `organization_permissions_moved`. Organization admins are managed through `/v1/organizations/:id/admin` instead.
        /// </summary>
        /// <param name="uid">
        /// The ID of the member.<br/>
        /// Example: ndfasllgPyCtREAqxxdyFKb
        /// </param>
        /// <param name="teamId">
        /// The unique team identifier<br/>
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateTeamMemberResponse> UpdateTeamMemberAsync(
            string uid,
            string teamId,

            global::Vercel.UpdateTeamMemberRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Team Member<br/>
        /// Update the membership of a Team Member on the Team specified by `teamId`, such as changing the _role_ of the member, or confirming a request to join the Team for an unconfirmed member. For members managed by team or organization Directory Sync, team roles and direct team permissions are read-only. Changes return `directory_sync_enabled` or `organization_directory_managed`, respectively. You can still update eligible project roles and local access groups, including groups that grant v0 access. The authenticated user must be an `OWNER` of the Team. An update that would leave the Team's organization without an organization admin is refused. Once an organization no longer reads organization roles from its billing Team, a change to `OrgAdmin` or `OrgViewer` there is refused with `organization_permissions_moved`. Organization admins are managed through `/v1/organizations/:id/admin` instead.
        /// </summary>
        /// <param name="uid">
        /// The ID of the member.<br/>
        /// Example: ndfasllgPyCtREAqxxdyFKb
        /// </param>
        /// <param name="teamId">
        /// The unique team identifier<br/>
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.UpdateTeamMemberResponse>> UpdateTeamMemberAsResponseAsync(
            string uid,
            string teamId,

            global::Vercel.UpdateTeamMemberRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Team Member<br/>
        /// Update the membership of a Team Member on the Team specified by `teamId`, such as changing the _role_ of the member, or confirming a request to join the Team for an unconfirmed member. For members managed by team or organization Directory Sync, team roles and direct team permissions are read-only. Changes return `directory_sync_enabled` or `organization_directory_managed`, respectively. You can still update eligible project roles and local access groups, including groups that grant v0 access. The authenticated user must be an `OWNER` of the Team. An update that would leave the Team's organization without an organization admin is refused. Once an organization no longer reads organization roles from its billing Team, a change to `OrgAdmin` or `OrgViewer` there is refused with `organization_permissions_moved`. Organization admins are managed through `/v1/organizations/:id/admin` instead.
        /// </summary>
        /// <param name="uid">
        /// The ID of the member.<br/>
        /// Example: ndfasllgPyCtREAqxxdyFKb
        /// </param>
        /// <param name="teamId">
        /// The unique team identifier<br/>
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="confirmed">
        /// Accept a user who requested access to the team.<br/>
        /// Example: true
        /// </param>
        /// <param name="role">
        /// The role in the team of the member.<br/>
        /// Default Value: MEMBER<br/>
        /// Example: VIEWER
        /// </param>
        /// <param name="teamPermissions">
        /// The team permissions to set for the member. Permissions must be available to the team and compatible with the team roles assigned to the member. For confirmed Directory Sync members, omit this field or send the unchanged permission set.<br/>
        /// Example: [CreateProject, FullProductionDeployment]
        /// </param>
        /// <param name="projects"></param>
        /// <param name="joinedFrom"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateTeamMemberResponse> UpdateTeamMemberAsync(
            string uid,
            string teamId,
            bool? confirmed = default,
            string? role = default,
            global::System.Collections.Generic.IList<global::Vercel.UpdateTeamMemberRequestTeamPermission>? teamPermissions = default,
            global::System.Collections.Generic.IList<global::Vercel.UpdateTeamMemberRequestProject>? projects = default,
            global::Vercel.UpdateTeamMemberRequestJoinedFrom? joinedFrom = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}