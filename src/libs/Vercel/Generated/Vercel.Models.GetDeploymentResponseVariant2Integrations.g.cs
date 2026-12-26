
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDeploymentResponseVariant2Integrations
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claimedAt")]
        public double? ClaimedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completedAt")]
        public double? CompletedAt { get; set; }

        /// <summary>
        /// Customer-facing guidance for the first resource variable or action override skipped during integration provisioning due to a reserved or invalid name. This warning alone does not fail the build. Omit names, prefixes, and values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("envVarWarning")]
        public string? EnvVarWarning { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skippedAt")]
        public double? SkippedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skippedBy")]
        public string? SkippedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetDeploymentResponseVariant2IntegrationsStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetDeploymentResponseVariant2IntegrationsStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentResponseVariant2Integrations" /> class.
        /// </summary>
        /// <param name="startedAt"></param>
        /// <param name="status"></param>
        /// <param name="claimedAt"></param>
        /// <param name="completedAt"></param>
        /// <param name="envVarWarning">
        /// Customer-facing guidance for the first resource variable or action override skipped during integration provisioning due to a reserved or invalid name. This warning alone does not fail the build. Omit names, prefixes, and values.
        /// </param>
        /// <param name="skippedAt"></param>
        /// <param name="skippedBy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDeploymentResponseVariant2Integrations(
            double startedAt,
            global::Vercel.GetDeploymentResponseVariant2IntegrationsStatus status,
            double? claimedAt,
            double? completedAt,
            string? envVarWarning,
            double? skippedAt,
            string? skippedBy)
        {
            this.ClaimedAt = claimedAt;
            this.CompletedAt = completedAt;
            this.EnvVarWarning = envVarWarning;
            this.SkippedAt = skippedAt;
            this.SkippedBy = skippedBy;
            this.StartedAt = startedAt;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeploymentResponseVariant2Integrations" /> class.
        /// </summary>
        public GetDeploymentResponseVariant2Integrations()
        {
        }

    }
}