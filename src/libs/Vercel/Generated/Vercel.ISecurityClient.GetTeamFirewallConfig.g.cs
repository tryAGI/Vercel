#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Read Team Firewall Configuration Version<br/>
        /// Read a single team-scoped WAF config version (`active`, `draft`, or `{n}`) from the `:configVersion` path segment. Team-scoped mirror of get-firewall-config; use list-team-firewall-config to fetch active + draft together.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKSharedd7a4595290a1a84d> GetTeamFirewallConfigAsync(
            string configVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read Team Firewall Configuration Version<br/>
        /// Read a single team-scoped WAF config version (`active`, `draft`, or `{n}`) from the `:configVersion` path segment. Team-scoped mirror of get-firewall-config; use list-team-firewall-config to fetch active + draft together.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKSharedd7a4595290a1a84d>> GetTeamFirewallConfigAsResponseAsync(
            string configVersion,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}