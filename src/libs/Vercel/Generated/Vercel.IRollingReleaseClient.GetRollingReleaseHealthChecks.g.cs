#nullable enable

namespace Vercel
{
    public partial interface IRollingReleaseClient
    {
        /// <summary>
        /// List the health checks of a rolling release stage<br/>
        /// Return the health-check runs of one stage of a rolling releases v2 release, newest first.
        /// </summary>
        /// <param name="idOrName">
        /// Project ID or project name (URL-encoded)
        /// </param>
        /// <param name="releaseId">
        /// The rolling release v2 release identifier<br/>
        /// Example: rel_abc123
        /// </param>
        /// <param name="stageIndex">
        /// The 0-based index into the release's stages<br/>
        /// Example: 0
        /// </param>
        /// <param name="limit">
        /// Maximum number of health checks to return (max 100)<br/>
        /// Example: 20
        /// </param>
        /// <param name="until">
        /// Get health checks with a healthCheckNumber below this one. Use the `next` value of the previous page.<br/>
        /// Example: 21
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.GetRollingReleaseHealthChecksResponse> GetRollingReleaseHealthChecksAsync(
            string idOrName,
            string releaseId,
            int stageIndex,
            int? limit = default,
            int? until = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List the health checks of a rolling release stage<br/>
        /// Return the health-check runs of one stage of a rolling releases v2 release, newest first.
        /// </summary>
        /// <param name="idOrName">
        /// Project ID or project name (URL-encoded)
        /// </param>
        /// <param name="releaseId">
        /// The rolling release v2 release identifier<br/>
        /// Example: rel_abc123
        /// </param>
        /// <param name="stageIndex">
        /// The 0-based index into the release's stages<br/>
        /// Example: 0
        /// </param>
        /// <param name="limit">
        /// Maximum number of health checks to return (max 100)<br/>
        /// Example: 20
        /// </param>
        /// <param name="until">
        /// Get health checks with a healthCheckNumber below this one. Use the `next` value of the previous page.<br/>
        /// Example: 21
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.GetRollingReleaseHealthChecksResponse>> GetRollingReleaseHealthChecksAsResponseAsync(
            string idOrName,
            string releaseId,
            int stageIndex,
            int? limit = default,
            int? until = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}