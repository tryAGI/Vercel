
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Read-time, derived view of a runtime finding that indicates Page Integrity enforcement was skipped on some responses (e.g. the origin CSP carried `strict-dynamic`). Never persisted — computed from PageIntegrityRuntimeFinding rows by `deriveEnforcementWarnings` and returned only in API responses.
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponseEnforcementWarning
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directive")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseEnforcementWarningDirectiveJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningDirective? Directive { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FirstSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LastSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observationCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ObservationCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseEnforcementWarningReasonJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningReason Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleDeploymentId")]
        public string? SampleDeploymentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("samplePath")]
        public string? SamplePath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseEnforcementWarningTypeJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseEnforcementWarning" /> class.
        /// </summary>
        /// <param name="firstSeen"></param>
        /// <param name="lastSeen"></param>
        /// <param name="observationCount"></param>
        /// <param name="directive"></param>
        /// <param name="reason"></param>
        /// <param name="sampleDeploymentId"></param>
        /// <param name="samplePath"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponseEnforcementWarning(
            double firstSeen,
            double lastSeen,
            double observationCount,
            global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningDirective? directive,
            global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningReason reason,
            string? sampleDeploymentId,
            string? samplePath,
            global::Vercel.GetPageIntegrityConfigResponseEnforcementWarningType type)
        {
            this.Directive = directive;
            this.FirstSeen = firstSeen;
            this.LastSeen = lastSeen;
            this.ObservationCount = observationCount;
            this.Reason = reason;
            this.SampleDeploymentId = sampleDeploymentId;
            this.SamplePath = samplePath;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseEnforcementWarning" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponseEnforcementWarning()
        {
        }

    }
}