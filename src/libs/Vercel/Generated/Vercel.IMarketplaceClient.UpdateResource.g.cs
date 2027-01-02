#nullable enable

namespace Vercel
{
    public partial interface IMarketplaceClient
    {
        /// <summary>
        /// Update Resource<br/>
        /// This endpoint updates an existing resource in the installation. All parameters are optional, allowing partial updates.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateResourceResponse> UpdateResourceAsync(
            string integrationConfigurationId,
            string resourceId,

            global::Vercel.UpdateResourceRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Resource<br/>
        /// This endpoint updates an existing resource in the installation. All parameters are optional, allowing partial updates.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.UpdateResourceResponse>> UpdateResourceAsResponseAsync(
            string integrationConfigurationId,
            string resourceId,

            global::Vercel.UpdateResourceRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Resource<br/>
        /// This endpoint updates an existing resource in the installation. All parameters are optional, allowing partial updates.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
        /// <param name="ownership"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="metadata"></param>
        /// <param name="billingPlan"></param>
        /// <param name="notification"></param>
        /// <param name="extras"></param>
        /// <param name="secrets"></param>
        /// <param name="customClaims">
        /// Custom claims embedded in the resource tokens Vercel mints for this resource.
        /// </param>
        /// <param name="callerClaims">
        /// Claims that can be set when minting a resource token with a user token. A claim set by the caller replaces the value given by custom claims. Never applies to tokens minted with a deployment or project OIDC token.
        /// </param>
        /// <param name="credentialTypes">
        /// The credential types the resource accepts: `static` for long-lived secrets, `oidc` for Vercel resource OIDC tokens. Can be set freely while the resource has none. After that, only to confirm a change Vercel requested with a secrets rotation, once it is complete. Without `static`, all long-lived secrets must be expired and removed, and no new ones minted or injected.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.UpdateResourceResponse> UpdateResourceAsync(
            string integrationConfigurationId,
            string resourceId,
            global::Vercel.UpdateResourceRequestOwnership? ownership = default,
            string? name = default,
            global::Vercel.UpdateResourceRequestStatus? status = default,
            object? metadata = default,
            global::Vercel.UpdateResourceRequestBillingPlan? billingPlan = default,
            global::Vercel.OneOf<global::Vercel.UpdateResourceRequestNotification, string>? notification = default,
            object? extras = default,
            global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.UpdateResourceRequestSecret>, global::Vercel.UpdateResourceRequestSecrets>? secrets = default,
            global::Vercel.UpdateResourceRequestCustomClaims? customClaims = default,
            global::Vercel.UpdateResourceRequestCallerClaims? callerClaims = default,
            global::System.Collections.Generic.IList<global::Vercel.UpdateResourceRequestCredentialType>? credentialTypes = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}