#nullable enable

namespace Vercel
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Create or Add Team to Organization<br/>
        /// Create a new team under an organization, or add an existing team. In `mode: "create"`, pass `slug` and `name` to create a new child team. In `mode: "create"`, `billingPlan` is optional and defaults to `platform`. In `mode: "link"`, pass `teamId` or `slug` to add an existing team. In `mode: "link"`, `billingPlan` is required (`platform` or `enterprise`). When the organization requires MFA, the team must already enforce MFA locally or the request fails with `409` (`team_mfa_enforcement_required`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team. Both modes return the organization-team link. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.OrganizationTeam> AddOrganizationTeamAsync(
            string organizationId,

            global::Vercel.AddOrganizationTeamRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or Add Team to Organization<br/>
        /// Create a new team under an organization, or add an existing team. In `mode: "create"`, pass `slug` and `name` to create a new child team. In `mode: "create"`, `billingPlan` is optional and defaults to `platform`. In `mode: "link"`, pass `teamId` or `slug` to add an existing team. In `mode: "link"`, `billingPlan` is required (`platform` or `enterprise`). When the organization requires MFA, the team must already enforce MFA locally or the request fails with `409` (`team_mfa_enforcement_required`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team. Both modes return the organization-team link. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.OrganizationTeam>> AddOrganizationTeamAsResponseAsync(
            string organizationId,

            global::Vercel.AddOrganizationTeamRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or Add Team to Organization<br/>
        /// Create a new team under an organization, or add an existing team. In `mode: "create"`, pass `slug` and `name` to create a new child team. In `mode: "create"`, `billingPlan` is optional and defaults to `platform`. In `mode: "link"`, pass `teamId` or `slug` to add an existing team. In `mode: "link"`, `billingPlan` is required (`platform` or `enterprise`). When the organization requires MFA, the team must already enforce MFA locally or the request fails with `409` (`team_mfa_enforcement_required`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team. Both modes return the organization-team link. This endpoint is in private beta. Contact your Vercel account team for access.
        /// </summary>
        /// <param name="organizationId">
        /// The ID or slug of the organization.
        /// </param>
        /// <param name="mode">
        /// Whether to create a new team under the organization ("create") or link an existing one ("link").
        /// </param>
        /// <param name="teamId">
        /// The ID of an existing team to add to the organization (link mode).
        /// </param>
        /// <param name="slug">
        /// The slug of an existing team to link, or the slug for a new team to create.
        /// </param>
        /// <param name="name">
        /// The display name for a new team. Required in create mode; rejected in link mode.
        /// </param>
        /// <param name="billingPlan">
        /// The billing plan for the child team. Required for `mode: "link"`. Optional for `mode: "create"` (defaults to `platform`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team.<br/>
        /// Example: platform
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.OrganizationTeam> AddOrganizationTeamAsync(
            string organizationId,
            global::Vercel.AddOrganizationTeamRequestMode mode,
            string? teamId = default,
            string? slug = default,
            string? name = default,
            global::Vercel.AddOrganizationTeamRequestBillingPlan? billingPlan = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}