#nullable enable

namespace Vercel
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Connect integration resource to project<br/>
        /// Connects an integration resource to a Vercel project. This endpoint establishes a connection between a provisioned integration resource (from storage APIs like `POST /v1/storage/stores/integration/direct`) and a specific Vercel project.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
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
        global::System.Threading.Tasks.Task ConnectIntegrationResourceToProjectAsync(
            string integrationConfigurationId,
            string resourceId,

            global::Vercel.ConnectIntegrationResourceToProjectRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect integration resource to project<br/>
        /// Connects an integration resource to a Vercel project. This endpoint establishes a connection between a provisioned integration resource (from storage APIs like `POST /v1/storage/stores/integration/direct`) and a specific Vercel project.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse> ConnectIntegrationResourceToProjectAsResponseAsync(
            string integrationConfigurationId,
            string resourceId,

            global::Vercel.ConnectIntegrationResourceToProjectRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect integration resource to project<br/>
        /// Connects an integration resource to a Vercel project. This endpoint establishes a connection between a provisioned integration resource (from storage APIs like `POST /v1/storage/stores/integration/direct`) and a specific Vercel project.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="resourceId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="envVarPrefix">
        /// Custom prefix for this connection’s environment variables. For example, `MY_APP` produces `MY_APP_DATABASE_URL`. Use uppercase letters, digits and single underscores between words. Start with a letter. Omit the field or pass `null` or an empty string to keep provider defaults. If a name is reserved, retry with a different prefix on the same resource.
        /// </param>
        /// <param name="envVarEnvironments">
        /// The environments to add the environment variables to. Defaults to `production`, `preview` and `development`. When `makeEnvVarsSensitive` is `true`, defaults to `production` and `preview`. Locked resources can only target `production`, which is also their default.
        /// </param>
        /// <param name="makeEnvVarsSensitive">
        /// When `true`, every environment variable added by this connection is created as `sensitive`, so its value cannot be read after creation. Sensitive environment variables cannot target `development`, so the request fails if `envVarEnvironments` includes `development`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task ConnectIntegrationResourceToProjectAsync(
            string integrationConfigurationId,
            string resourceId,
            string projectId,
            string? teamId = default,
            string? slug = default,
            string? envVarPrefix = default,
            global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.EnvVarEnvironments?, string>>? envVarEnvironments = default,
            bool? makeEnvVarsSensitive = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}