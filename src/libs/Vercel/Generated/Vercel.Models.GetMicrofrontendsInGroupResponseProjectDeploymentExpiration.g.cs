
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Deprecated. Use /v1/settings/deployment-retention instead.
    /// </summary>
    [global::System.Obsolete("This model marked as deprecated.")]
    public sealed partial class GetMicrofrontendsInGroupResponseProjectDeploymentExpiration
    {
        /// <summary>
        /// Minimum number of production deployments to keep for this project, even if they are over the production expiration limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deploymentsToKeep")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? DeploymentsToKeep { get; set; }

        /// <summary>
        /// Number of days to keep non-production deployments (mostly preview deployments) before soft deletion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationDays")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? ExpirationDays { get; set; }

        /// <summary>
        /// Number of days to keep canceled deployments before soft deletion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationDaysCanceled")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? ExpirationDaysCanceled { get; set; }

        /// <summary>
        /// Number of days to keep errored deployments before soft deletion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationDaysErrored")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? ExpirationDaysErrored { get; set; }

        /// <summary>
        /// Number of days to keep production deployments before soft deletion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationDaysProduction")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? ExpirationDaysProduction { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsInGroupResponseProjectDeploymentExpiration" /> class.
        /// </summary>
        /// <param name="deploymentsToKeep">
        /// Minimum number of production deployments to keep for this project, even if they are over the production expiration limit.
        /// </param>
        /// <param name="expirationDays">
        /// Number of days to keep non-production deployments (mostly preview deployments) before soft deletion.
        /// </param>
        /// <param name="expirationDaysCanceled">
        /// Number of days to keep canceled deployments before soft deletion.
        /// </param>
        /// <param name="expirationDaysErrored">
        /// Number of days to keep errored deployments before soft deletion.
        /// </param>
        /// <param name="expirationDaysProduction">
        /// Number of days to keep production deployments before soft deletion.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsInGroupResponseProjectDeploymentExpiration(
            double? deploymentsToKeep,
            double? expirationDays,
            double? expirationDaysCanceled,
            double? expirationDaysErrored,
            double? expirationDaysProduction)
        {
            this.DeploymentsToKeep = deploymentsToKeep;
            this.ExpirationDays = expirationDays;
            this.ExpirationDaysCanceled = expirationDaysCanceled;
            this.ExpirationDaysErrored = expirationDaysErrored;
            this.ExpirationDaysProduction = expirationDaysProduction;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsInGroupResponseProjectDeploymentExpiration" /> class.
        /// </summary>
        public GetMicrofrontendsInGroupResponseProjectDeploymentExpiration()
        {
        }

    }
}