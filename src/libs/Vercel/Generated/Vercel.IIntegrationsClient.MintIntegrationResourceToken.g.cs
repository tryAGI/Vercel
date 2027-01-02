#nullable enable

namespace Vercel
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Mint an integration resource token<br/>
        /// Mint a short-lived, resource-scoped OIDC token. With a deployment's or project's `VERCEL_OIDC_TOKEN`, the token is for that project's environment, and the resource must be connected to it. The resource is addressed by id or by the URL-encoded `{product-alias}[/{prefix}]`. With a user's Vercel token, the token is for that team member, and no project is involved. A member may mint when they may reveal the resource's secrets, and minting is a sensitive action that may require a step-up challenge. The token names no environment, and `act` identifies the member as Marketplace SSO does: `sub` is `account:{opaque account id}:user:{opaque member id}` and `user_role` is `ADMIN` or `USER`. The resource is addressed by id, or by the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}`, since names and provider resource ids can repeat across products. A member may also set the claims the resource lets callers set, such as one that narrows the token to part of the resource. Tokens expire after 15 minutes.
        /// </summary>
        /// <param name="resource">
        /// A resource id, or the URL-encoded `{product-alias}[/{prefix}]` of the resource of that product connected to the project with that env var prefix (no prefix selects the connection without one). Minting with a user token takes a resource id, or the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}` of a resource of that product, instead.
        /// </param>
        /// <param name="role">
        /// One of the roles the resource defines. Defaults to the resource’s default role.
        /// </param>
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
        global::System.Threading.Tasks.Task<global::Vercel.MintIntegrationResourceTokenResponse> MintIntegrationResourceTokenAsync(
            string resource,

            global::Vercel.MintIntegrationResourceTokenRequest request,
            string? role = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mint an integration resource token<br/>
        /// Mint a short-lived, resource-scoped OIDC token. With a deployment's or project's `VERCEL_OIDC_TOKEN`, the token is for that project's environment, and the resource must be connected to it. The resource is addressed by id or by the URL-encoded `{product-alias}[/{prefix}]`. With a user's Vercel token, the token is for that team member, and no project is involved. A member may mint when they may reveal the resource's secrets, and minting is a sensitive action that may require a step-up challenge. The token names no environment, and `act` identifies the member as Marketplace SSO does: `sub` is `account:{opaque account id}:user:{opaque member id}` and `user_role` is `ADMIN` or `USER`. The resource is addressed by id, or by the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}`, since names and provider resource ids can repeat across products. A member may also set the claims the resource lets callers set, such as one that narrows the token to part of the resource. Tokens expire after 15 minutes.
        /// </summary>
        /// <param name="resource">
        /// A resource id, or the URL-encoded `{product-alias}[/{prefix}]` of the resource of that product connected to the project with that env var prefix (no prefix selects the connection without one). Minting with a user token takes a resource id, or the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}` of a resource of that product, instead.
        /// </param>
        /// <param name="role">
        /// One of the roles the resource defines. Defaults to the resource’s default role.
        /// </param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.MintIntegrationResourceTokenResponse>> MintIntegrationResourceTokenAsResponseAsync(
            string resource,

            global::Vercel.MintIntegrationResourceTokenRequest request,
            string? role = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mint an integration resource token<br/>
        /// Mint a short-lived, resource-scoped OIDC token. With a deployment's or project's `VERCEL_OIDC_TOKEN`, the token is for that project's environment, and the resource must be connected to it. The resource is addressed by id or by the URL-encoded `{product-alias}[/{prefix}]`. With a user's Vercel token, the token is for that team member, and no project is involved. A member may mint when they may reveal the resource's secrets, and minting is a sensitive action that may require a step-up challenge. The token names no environment, and `act` identifies the member as Marketplace SSO does: `sub` is `account:{opaque account id}:user:{opaque member id}` and `user_role` is `ADMIN` or `USER`. The resource is addressed by id, or by the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}`, since names and provider resource ids can repeat across products. A member may also set the claims the resource lets callers set, such as one that narrows the token to part of the resource. Tokens expire after 15 minutes.
        /// </summary>
        /// <param name="resource">
        /// A resource id, or the URL-encoded `{product-alias}[/{prefix}]` of the resource of that product connected to the project with that env var prefix (no prefix selects the connection without one). Minting with a user token takes a resource id, or the URL-encoded `{product-alias}/{name}` or `{product-alias}/{provider resource id}` of a resource of that product, instead.
        /// </param>
        /// <param name="role">
        /// One of the roles the resource defines. Defaults to the resource’s default role.
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="claims">
        /// Claims to set on the token, by name. Only when minting with a user token, and only the claims the resource lets callers set. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be set.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.MintIntegrationResourceTokenResponse> MintIntegrationResourceTokenAsync(
            string resource,
            string? role = default,
            string? teamId = default,
            string? slug = default,
            global::System.Collections.Generic.Dictionary<string, string>? claims = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}