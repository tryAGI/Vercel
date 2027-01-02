#nullable enable

namespace Vercel
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Get Organization Directory Sync Group<br/>
        /// Get one group from the organization's Identity Provider directory, joined with its Directory Sync group configuration when one exists.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="groupId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.OrganizationDirectorySyncGroup> GetOrganizationDsyncGroupAsync(
            string organizationId,
            string groupId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Organization Directory Sync Group<br/>
        /// Get one group from the organization's Identity Provider directory, joined with its Directory Sync group configuration when one exists.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="groupId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.OrganizationDirectorySyncGroup>> GetOrganizationDsyncGroupAsResponseAsync(
            string organizationId,
            string groupId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}