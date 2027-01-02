#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Read Project Firewall Configurations for a Team<br/>
        /// Batch-read of the active firewall config for a set of the team's projects. Accepts a comma-separated list of project ids and returns a map of project id to the joined project (id, name, slug, avatar) and its public active firewall config (`null` when the project has none). Projects that are unknown to the team, deleted, or not readable by the caller are omitted from the map.
        /// </summary>
        /// <param name="projectIds"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.Dictionary<string, global::Vercel.GetTeamFirewallConfigProjectsResponse2>> GetTeamFirewallConfigProjectsAsync(
            string projectIds,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Read Project Firewall Configurations for a Team<br/>
        /// Batch-read of the active firewall config for a set of the team's projects. Accepts a comma-separated list of project ids and returns a map of project id to the joined project (id, name, slug, avatar) and its public active firewall config (`null` when the project has none). Projects that are unknown to the team, deleted, or not readable by the caller are omitted from the map.
        /// </summary>
        /// <param name="projectIds"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::System.Collections.Generic.Dictionary<string, global::Vercel.GetTeamFirewallConfigProjectsResponse2>>> GetTeamFirewallConfigProjectsAsResponseAsync(
            string projectIds,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}