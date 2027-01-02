#nullable enable

namespace Vercel
{
    public partial interface ISecurityClient
    {
        /// <summary>
        /// Returns activated WAF config<br/>
        /// Lists WAF configs for a project. Before the first publish, `active` is an empty config with version 0, an empty `id`, and `updatedAt` set to the Unix epoch. This default is not stored or included on `fromVersion` pages. `draft` is null when no draft exists.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared206a75b963f9a9da> GetSecurityFirewallConfigAsync(
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Returns activated WAF config<br/>
        /// Lists WAF configs for a project. Before the first publish, `active` is an empty config with version 0, an empty `id`, and `updatedAt` set to the Unix epoch. This default is not stored or included on `fromVersion` pages. `draft` is null when no draft exists.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKShared206a75b963f9a9da>> GetSecurityFirewallConfigAsResponseAsync(
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}