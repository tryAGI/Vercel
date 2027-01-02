#nullable enable

namespace Vercel
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// List Organization Teams<br/>
        /// List up to 100 teams in an organization, each enriched with the team's slug, name, and avatar. Set `includeMemberCount` to include counts that include pending memberships and organization Directory Sync grants, while excluding suppressed memberships and email invitations without a membership record. Teams whose underlying record no longer exists are omitted, so a page may contain fewer teams than the page size (or be empty) while still returning a `cursor`; paginate until `cursor` is absent. With `billingPlan=enterprise`, `teams` contains the organization's billing team and Enterprise child teams. With `billingPlan=platform`, it contains Platform child teams, including legacy child links without a billing plan. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor.
        /// </param>
        /// <param name="billingPlan">
        /// Filter by child-team billing plan. Enterprise includes the org billing team. Platform includes legacy child links with no billing plan and excludes the org billing team.
        /// </param>
        /// <param name="includeMemberCount">
        /// When true, includes each team's member count, including organization Directory Sync members. Counting Directory Sync members can add latency.
        /// </param>
        /// <param name="includeAuthenticationStatus">
        /// When true, includes the requesting OrgAdmin's authentication status for each child team where it can be determined.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ListOrganizationTeamsResponse> ListOrganizationTeamsAsync(
            string organizationId,
            string? cursor = default,
            global::Vercel.ListOrganizationTeamsBillingPlan? billingPlan = default,
            bool? includeMemberCount = default,
            bool? includeAuthenticationStatus = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Organization Teams<br/>
        /// List up to 100 teams in an organization, each enriched with the team's slug, name, and avatar. Set `includeMemberCount` to include counts that include pending memberships and organization Directory Sync grants, while excluding suppressed memberships and email invitations without a membership record. Teams whose underlying record no longer exists are omitted, so a page may contain fewer teams than the page size (or be empty) while still returning a `cursor`; paginate until `cursor` is absent. With `billingPlan=enterprise`, `teams` contains the organization's billing team and Enterprise child teams. With `billingPlan=platform`, it contains Platform child teams, including legacy child links without a billing plan. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor.
        /// </param>
        /// <param name="billingPlan">
        /// Filter by child-team billing plan. Enterprise includes the org billing team. Platform includes legacy child links with no billing plan and excludes the org billing team.
        /// </param>
        /// <param name="includeMemberCount">
        /// When true, includes each team's member count, including organization Directory Sync members. Counting Directory Sync members can add latency.
        /// </param>
        /// <param name="includeAuthenticationStatus">
        /// When true, includes the requesting OrgAdmin's authentication status for each child team where it can be determined.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListOrganizationTeamsResponse>> ListOrganizationTeamsAsResponseAsync(
            string organizationId,
            string? cursor = default,
            global::Vercel.ListOrganizationTeamsBillingPlan? billingPlan = default,
            bool? includeMemberCount = default,
            bool? includeAuthenticationStatus = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}