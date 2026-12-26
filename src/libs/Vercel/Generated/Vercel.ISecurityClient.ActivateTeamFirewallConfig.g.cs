#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Activate Team Firewall Configuration<br/>
        /// Promotes a team-scoped WAF draft (or a previously published version) to active and projects it to the team security config (`PK=team_&lt;id&gt;`, `SK=v1_sc`) row in the proxy metadata table via {@link applyToTeam}. Team-scoped mirror of activate-firewall-config; there is no project apply or seawall replication.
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
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> ActivateTeamFirewallConfigAsync(
            string configVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Activate Team Firewall Configuration<br/>
        /// Promotes a team-scoped WAF draft (or a previously published version) to active and projects it to the team security config (`PK=team_&lt;id&gt;`, `SK=v1_sc`) row in the proxy metadata table via {@link applyToTeam}. Team-scoped mirror of activate-firewall-config; there is no project apply or seawall replication.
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
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedd7a4595290a1a84d>> ActivateTeamFirewallConfigAsResponseAsync(
            string configVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}