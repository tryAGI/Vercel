#nullable enable

namespace Vercel
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Resolve the installation of an access token<br/>
        /// Returns the ID of the installation that the authenticating access token belongs to, for an integration that stored a token without its installation ID. Renewing short-lived access tokens requires that ID. Authenticated by the access token plus the integration's client ID and secret, so a leaked access token on its own cannot be mapped to its installation. The installation is read from the token, never from the request.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ResolveConfigurationResponse> ResolveConfigurationAsync(

            global::Vercel.ResolveConfigurationRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve the installation of an access token<br/>
        /// Returns the ID of the installation that the authenticating access token belongs to, for an integration that stored a token without its installation ID. Renewing short-lived access tokens requires that ID. Authenticated by the access token plus the integration's client ID and secret, so a leaked access token on its own cannot be mapped to its installation. The installation is read from the token, never from the request.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ResolveConfigurationResponse>> ResolveConfigurationAsResponseAsync(

            global::Vercel.ResolveConfigurationRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve the installation of an access token<br/>
        /// Returns the ID of the installation that the authenticating access token belongs to, for an integration that stored a token without its installation ID. Renewing short-lived access tokens requires that ID. Authenticated by the access token plus the integration's client ID and secret, so a leaked access token on its own cannot be mapped to its installation. The installation is read from the token, never from the request.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientSecret"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ResolveConfigurationResponse> ResolveConfigurationAsync(
            string clientId,
            string clientSecret,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}