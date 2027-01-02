
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Deprecated. Use /v1/settings/deployment-retention instead.
    /// </summary>
    [global::System.Obsolete("This model marked as deprecated.")]
    public sealed partial class PatchTeamRequestDefaultExpirationSettings
    {
        /// <summary>
        /// The time period to keep non-production deployments for<br/>
        /// Example: 1y
        /// </summary>
        /// <example>1y</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiration")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PatchTeamRequestDefaultExpirationSettingsExpirationJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpiration? Expiration { get; set; }

        /// <summary>
        /// The time period to keep production deployments for<br/>
        /// Example: 1y
        /// </summary>
        /// <example>1y</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationProduction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PatchTeamRequestDefaultExpirationSettingsExpirationProductionJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationProduction? ExpirationProduction { get; set; }

        /// <summary>
        /// The time period to keep canceled deployments for<br/>
        /// Example: 1y
        /// </summary>
        /// <example>1y</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationCanceled")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PatchTeamRequestDefaultExpirationSettingsExpirationCanceledJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationCanceled? ExpirationCanceled { get; set; }

        /// <summary>
        /// The time period to keep errored deployments for<br/>
        /// Example: 1y
        /// </summary>
        /// <example>1y</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationErrored")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PatchTeamRequestDefaultExpirationSettingsExpirationErroredJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationErrored? ExpirationErrored { get; set; }

        /// <summary>
        /// When true, opts a Pro team out of the upcoming deployment-storage retention reduce. Does not change expiration settings. Unmetered teams also require acknowledgeStorageBilling.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keepCurrentRetention")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? KeepCurrentRetention { get; set; }

        /// <summary>
        /// Required with keepCurrentRetention for unmetered Pro teams; acknowledges that keeping current retention will incur storage billing on a later date.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("acknowledgeStorageBilling")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? AcknowledgeStorageBilling { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchTeamRequestDefaultExpirationSettings" /> class.
        /// </summary>
        /// <param name="expiration">
        /// The time period to keep non-production deployments for<br/>
        /// Example: 1y
        /// </param>
        /// <param name="expirationProduction">
        /// The time period to keep production deployments for<br/>
        /// Example: 1y
        /// </param>
        /// <param name="expirationCanceled">
        /// The time period to keep canceled deployments for<br/>
        /// Example: 1y
        /// </param>
        /// <param name="expirationErrored">
        /// The time period to keep errored deployments for<br/>
        /// Example: 1y
        /// </param>
        /// <param name="keepCurrentRetention">
        /// When true, opts a Pro team out of the upcoming deployment-storage retention reduce. Does not change expiration settings. Unmetered teams also require acknowledgeStorageBilling.
        /// </param>
        /// <param name="acknowledgeStorageBilling">
        /// Required with keepCurrentRetention for unmetered Pro teams; acknowledges that keeping current retention will incur storage billing on a later date.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchTeamRequestDefaultExpirationSettings(
            global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpiration? expiration,
            global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationProduction? expirationProduction,
            global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationCanceled? expirationCanceled,
            global::Vercel.PatchTeamRequestDefaultExpirationSettingsExpirationErrored? expirationErrored,
            bool? keepCurrentRetention,
            bool? acknowledgeStorageBilling)
        {
            this.Expiration = expiration;
            this.ExpirationProduction = expirationProduction;
            this.ExpirationCanceled = expirationCanceled;
            this.ExpirationErrored = expirationErrored;
            this.KeepCurrentRetention = keepCurrentRetention;
            this.AcknowledgeStorageBilling = acknowledgeStorageBilling;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchTeamRequestDefaultExpirationSettings" /> class.
        /// </summary>
        public PatchTeamRequestDefaultExpirationSettings()
        {
        }

    }
}