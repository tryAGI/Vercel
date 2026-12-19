#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Modify Team Firewall Draft Configuration<br/>
        /// Modify the team-scoped WAF draft config (e.g. add a custom rule). Mirrors the project-scoped modify-firewall-config endpoint but persists to the team's security config draft (`v1_sc#draft`) instead of a project config. The draft is authored only; it is not projected to the proxy metadata row here.
        /// </summary>
        /// <param name="configVersion"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> ModifyTeamFirewallConfigDraftAsync(
            string configVersion,

            global::Vercel.AutoSDKShared28527e5724c9dbe4 request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Modify Team Firewall Draft Configuration<br/>
        /// Modify the team-scoped WAF draft config (e.g. add a custom rule). Mirrors the project-scoped modify-firewall-config endpoint but persists to the team's security config draft (`v1_sc#draft`) instead of a project config. The draft is authored only; it is not projected to the proxy metadata row here.
        /// </summary>
        /// <param name="configVersion"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedd7a4595290a1a84d>> ModifyTeamFirewallConfigDraftAsResponseAsync(
            string configVersion,

            global::Vercel.AutoSDKShared28527e5724c9dbe4 request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Modify Team Firewall Draft Configuration<br/>
        /// Modify the team-scoped WAF draft config (e.g. add a custom rule). Mirrors the project-scoped modify-firewall-config endpoint but persists to the team's security config draft (`v1_sc#draft`) instead of a project config. The draft is authored only; it is not projected to the proxy metadata row here.
        /// </summary>
        /// <param name="configVersion"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> ModifyTeamFirewallConfigDraftAsync(
            string configVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}