
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Runtime Page Integrity compatibility warning observed by the proxy. These rows intentionally use an `SK` prefix that sorts after `header~`. Proxy metadata queries read `config..header~`; keeping runtime findings outside that range prevents warnings from being shipped back to edge metadata as enforcement config.
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponseRuntimeFinding
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directive")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseRuntimeFindingDirectiveJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingDirective? Directive { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcementSkipped")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnforcementSkipped { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FirstSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastNotifiedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LastNotifiedAt { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageIntegrityMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode PageIntegrityMode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("PK")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pk { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseRuntimeFindingReasonJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingReason Reason { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("SK")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sk { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseRuntimeFindingTypeJsonConverter))]
        public global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseRuntimeFinding" /> class.
        /// </summary>
        /// <param name="enforcementSkipped"></param>
        /// <param name="firstSeen"></param>
        /// <param name="lastNotifiedAt"></param>
        /// <param name="lastSeen"></param>
        /// <param name="observationCount"></param>
        /// <param name="ownerId"></param>
        /// <param name="pageIntegrityMode"></param>
        /// <param name="pk"></param>
        /// <param name="sk"></param>
        /// <param name="directive"></param>
        /// <param name="reason"></param>
        /// <param name="sampleDeploymentId"></param>
        /// <param name="samplePath"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponseRuntimeFinding(
            bool enforcementSkipped,
            double firstSeen,
            double lastNotifiedAt,
            double lastSeen,
            double observationCount,
            string ownerId,
            global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingPageIntegrityMode pageIntegrityMode,
            string pk,
            string sk,
            global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingDirective? directive,
            global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingReason reason,
            string? sampleDeploymentId,
            string? samplePath,
            global::Vercel.GetPageIntegrityConfigResponseRuntimeFindingType type)
        {
            this.Directive = directive;
            this.EnforcementSkipped = enforcementSkipped;
            this.FirstSeen = firstSeen;
            this.LastNotifiedAt = lastNotifiedAt;
            this.LastSeen = lastSeen;
            this.ObservationCount = observationCount;
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.PageIntegrityMode = pageIntegrityMode;
            this.Pk = pk ?? throw new global::System.ArgumentNullException(nameof(pk));
            this.Reason = reason;
            this.SampleDeploymentId = sampleDeploymentId;
            this.SamplePath = samplePath;
            this.Sk = sk ?? throw new global::System.ArgumentNullException(nameof(sk));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseRuntimeFinding" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponseRuntimeFinding()
        {
        }

    }
}