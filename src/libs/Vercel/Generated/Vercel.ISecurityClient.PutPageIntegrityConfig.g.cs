#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Update Page Integrity Config<br/>
        /// Create or update the Page Integrity configuration for a project
        /// </summary>
        /// <param name="projectId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.PutPageIntegrityConfigResponse> PutPageIntegrityConfigAsync(
            string projectId,

            global::Vercel.PutPageIntegrityConfigRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Page Integrity Config<br/>
        /// Create or update the Page Integrity configuration for a project
        /// </summary>
        /// <param name="projectId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PutPageIntegrityConfigResponse>> PutPageIntegrityConfigAsResponseAsync(
            string projectId,

            global::Vercel.PutPageIntegrityConfigRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Page Integrity Config<br/>
        /// Create or update the Page Integrity configuration for a project
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="enabled"></param>
        /// <param name="mode"></param>
        /// <param name="enforcementScope"></param>
        /// <param name="enforcePercentage">
        /// Default Value: 0
        /// </param>
        /// <param name="newResourceBlockingPolicy">
        /// Default Value: allow
        /// </param>
        /// <param name="allowUnsafeScriptSrcKeywords">
        /// Default Value: false
        /// </param>
        /// <param name="omitScriptNonce">
        /// Default Value: false
        /// </param>
        /// <param name="enabledForPaths"></param>
        /// <param name="notifications"></param>
        /// <param name="connectSrcNormalizationRules"></param>
        /// <param name="scriptApprovalRules"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PutPageIntegrityConfigResponse> PutPageIntegrityConfigAsync(
            string projectId,
            bool enabled,
            global::Vercel.PutPageIntegrityConfigRequestMode mode,
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestEnabledForPath> enabledForPaths,
            string? teamId = default,
            string? slug = default,
            global::Vercel.PutPageIntegrityConfigRequestEnforcementScope? enforcementScope = default,
            int? enforcePercentage = default,
            global::Vercel.PutPageIntegrityConfigRequestNewResourceBlockingPolicy? newResourceBlockingPolicy = default,
            bool? allowUnsafeScriptSrcKeywords = default,
            bool? omitScriptNonce = default,
            global::Vercel.PutPageIntegrityConfigRequestNotifications? notifications = default,
            global::Vercel.PutPageIntegrityConfigRequestConnectSrcNormalizationRules? connectSrcNormalizationRules = default,
            global::Vercel.PutPageIntegrityConfigRequestScriptApprovalRules? scriptApprovalRules = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}