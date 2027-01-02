#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Put Team Firewall Configuration<br/>
        /// Replace the team-scoped WAF config with the provided rules and settings, then publish and project it — the team analog of put-config and the whole-config counterpart to update-team-firewall-config (single patch). Force-applies straight to active, bypassing the draft flow; any existing draft is preserved by re-applying its staged changes on top of the new version.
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
        global::System.Threading.Tasks.Task<global::Vercel.PutTeamFirewallConfigResponse> PutTeamFirewallConfigAsync(

            global::Vercel.PutTeamFirewallConfigRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Put Team Firewall Configuration<br/>
        /// Replace the team-scoped WAF config with the provided rules and settings, then publish and project it — the team analog of put-config and the whole-config counterpart to update-team-firewall-config (single patch). Force-applies straight to active, bypassing the draft flow; any existing draft is preserved by re-applying its staged changes on top of the new version.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PutTeamFirewallConfigResponse>> PutTeamFirewallConfigAsResponseAsync(

            global::Vercel.PutTeamFirewallConfigRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Put Team Firewall Configuration<br/>
        /// Replace the team-scoped WAF config with the provided rules and settings, then publish and project it — the team analog of put-config and the whole-config counterpart to update-team-firewall-config (single patch). Force-applies straight to active, bypassing the draft flow; any existing draft is preserved by re-applying its staged changes on top of the new version.
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="firewallEnabled"></param>
        /// <param name="managedRules"></param>
        /// <param name="crs"></param>
        /// <param name="rules"></param>
        /// <param name="rulesets"></param>
        /// <param name="ips"></param>
        /// <param name="botIdEnabled">
        /// Enable BotID Deep Analysis. Deep Analysis requires Pro or Enterprise. Basic BotID is available on all plans.
        /// </param>
        /// <param name="logHeaders"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PutTeamFirewallConfigResponse> PutTeamFirewallConfigAsync(
            bool firewallEnabled,
            string? teamId = default,
            string? slug = default,
            object? managedRules = default,
            global::Vercel.PutTeamFirewallConfigRequestCrs? crs = default,
            global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRule>? rules = default,
            global::Vercel.AnyOf<global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRuleset>, global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestRulesets2>>? rulesets = default,
            global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestIp>? ips = default,
            bool? botIdEnabled = default,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? logHeaders = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}