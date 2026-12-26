
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectIntegrationResourceToProjectRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// Custom prefix for this connection’s environment variables. For example, `MY_APP` produces `MY_APP_DATABASE_URL`. Use uppercase letters, digits and single underscores between words. Start with a letter. Omit the field or pass `null` or an empty string to keep provider defaults. If a name is reserved, retry with a different prefix on the same resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("envVarPrefix")]
        public string? EnvVarPrefix { get; set; }

        /// <summary>
        /// The environments to add the environment variables to. Defaults to `production`, `preview` and `development`. When `makeEnvVarsSensitive` is `true`, defaults to `production` and `preview`. Locked resources can only target `production`, which is also their default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("envVarEnvironments")]
        public global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.EnvVarEnvironments?, string>>? EnvVarEnvironments { get; set; }

        /// <summary>
        /// When `true`, every environment variable added by this connection is created as `sensitive`, so its value cannot be read after creation. Sensitive environment variables cannot target `development`, so the request fails if `envVarEnvironments` includes `development`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("makeEnvVarsSensitive")]
        public bool? MakeEnvVarsSensitive { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectIntegrationResourceToProjectRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectIntegrationResourceToProjectRequest(
            string projectId,
            string? envVarPrefix,
            global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.EnvVarEnvironments?, string>>? envVarEnvironments,
            bool? makeEnvVarsSensitive)
        {
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.EnvVarPrefix = envVarPrefix;
            this.EnvVarEnvironments = envVarEnvironments;
            this.MakeEnvVarsSensitive = makeEnvVarsSensitive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectIntegrationResourceToProjectRequest" /> class.
        /// </summary>
        public ConnectIntegrationResourceToProjectRequest()
        {
        }

    }
}