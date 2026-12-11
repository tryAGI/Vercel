#nullable enable

namespace Vercel
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Delete Team from Organization<br/>
        /// Delete a team in an organization. This call deletes the team. The team does not continue as a team outside the organization. Vercel deletes the projects, domains, aliases, and deployments of the team in the background. After the call, `GET /v2/teams/{teamId}` returns `403` (`Not authorized`), not `404`. The team does not appear in `GET /v1/organizations/{organizationId}/teams`. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="targetTeamId">
        /// The ID of the team to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.RemoveOrganizationTeamResponse> RemoveOrganizationTeamAsync(
            string organizationId,
            string targetTeamId,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Team from Organization<br/>
        /// Delete a team in an organization. This call deletes the team. The team does not continue as a team outside the organization. Vercel deletes the projects, domains, aliases, and deployments of the team in the background. After the call, `GET /v2/teams/{teamId}` returns `403` (`Not authorized`), not `404`. The team does not appear in `GET /v1/organizations/{organizationId}/teams`. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="targetTeamId">
        /// The ID of the team to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.RemoveOrganizationTeamResponse>> RemoveOrganizationTeamAsResponseAsync(
            string organizationId,
            string targetTeamId,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}