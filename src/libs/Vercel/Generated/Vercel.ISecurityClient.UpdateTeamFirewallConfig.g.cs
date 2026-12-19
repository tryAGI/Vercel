#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Update Team Firewall Configuration<br/>
        /// Apply a single patch to the team-scoped WAF config, publishing straight to active and projecting it to the team security config metadata row via {@link applyToTeam} — bypassing the draft → modify-team-firewall-config → activate-team-firewall-config flow. Any existing draft is preserved (its staged changes are re-applied on top of the new version). Team-scoped mirror of update-config (the single-patch counterpart to put-team-firewall-config).
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> UpdateTeamFirewallConfigAsync(

            global::Vercel.AutoSDKShared28527e5724c9dbe4 request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Team Firewall Configuration<br/>
        /// Apply a single patch to the team-scoped WAF config, publishing straight to active and projecting it to the team security config metadata row via {@link applyToTeam} — bypassing the draft → modify-team-firewall-config → activate-team-firewall-config flow. Any existing draft is preserved (its staged changes are re-applied on top of the new version). Team-scoped mirror of update-config (the single-patch counterpart to put-team-firewall-config).
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedd7a4595290a1a84d>> UpdateTeamFirewallConfigAsResponseAsync(

            global::Vercel.AutoSDKShared28527e5724c9dbe4 request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Team Firewall Configuration<br/>
        /// Apply a single patch to the team-scoped WAF config, publishing straight to active and projecting it to the team security config metadata row via {@link applyToTeam} — bypassing the draft → modify-team-firewall-config → activate-team-firewall-config flow. Any existing draft is preserved (its staged changes are re-applied on top of the new version). Team-scoped mirror of update-config (the single-patch counterpart to put-team-firewall-config).
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> UpdateTeamFirewallConfigAsync(
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}