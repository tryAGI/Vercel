
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The project's most recent release, or null when none started in the last 90 days
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant2RollingRelease
    {
        /// <summary>
        /// Present when the release was aborted
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("abort")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseAbort? Abort { get; set; }

        /// <summary>
        /// The deployment serving production traffic when the release started
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseDeployment")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeployment? BaseDeployment { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the release completed or was aborted<br/>
        /// Example: 1716212300000L
        /// </summary>
        /// <example>1716212300000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("finishedAt")]
        public double? FinishedAt { get; set; }

        /// <summary>
        /// The health-check run whose pass started the promotion<br/>
        /// Example: 30
        /// </summary>
        /// <example>30</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("promotedByHealthCheckNumber")]
        public double? PromotedByHealthCheckNumber { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the release started promoting the target deployment<br/>
        /// Example: 1716212000000L
        /// </summary>
        /// <example>1716212000000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("promotingAt")]
        public double? PromotingAt { get; set; }

        /// <summary>
        /// The release's identifier<br/>
        /// Example: rel_abc123
        /// </summary>
        /// <example>rel_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("releaseId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ReleaseId { get; set; }

        /// <summary>
        /// The 0-based index into `stages` of the latest stage the release entered<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stageIndex")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StageIndex { get; set; }

        /// <summary>
        /// Every stage before the final 100% stage
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStage> Stages { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the release started<br/>
        /// Example: 1716210500000L
        /// </summary>
        /// <example>1716210500000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartedAt { get; set; }

        /// <summary>
        /// The release's status. `PROMOTING` means the last stage passed and the target deployment is being promoted to production<br/>
        /// Example: ACTIVE
        /// </summary>
        /// <example>ACTIVE</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseV2ResponseVariant2RollingReleaseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStatus Status { get; set; }

        /// <summary>
        /// The deployment being rolled out
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetDeployment")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeployment? TargetDeployment { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingRelease" /> class.
        /// </summary>
        /// <param name="releaseId">
        /// The release's identifier<br/>
        /// Example: rel_abc123
        /// </param>
        /// <param name="stageIndex">
        /// The 0-based index into `stages` of the latest stage the release entered<br/>
        /// Example: 1
        /// </param>
        /// <param name="stages">
        /// Every stage before the final 100% stage
        /// </param>
        /// <param name="startedAt">
        /// Unix timestamp in milliseconds when the release started<br/>
        /// Example: 1716210500000L
        /// </param>
        /// <param name="status">
        /// The release's status. `PROMOTING` means the last stage passed and the target deployment is being promoted to production<br/>
        /// Example: ACTIVE
        /// </param>
        /// <param name="abort">
        /// Present when the release was aborted
        /// </param>
        /// <param name="baseDeployment">
        /// The deployment serving production traffic when the release started
        /// </param>
        /// <param name="finishedAt">
        /// Unix timestamp in milliseconds when the release completed or was aborted<br/>
        /// Example: 1716212300000L
        /// </param>
        /// <param name="promotedByHealthCheckNumber">
        /// The health-check run whose pass started the promotion<br/>
        /// Example: 30
        /// </param>
        /// <param name="promotingAt">
        /// Unix timestamp in milliseconds when the release started promoting the target deployment<br/>
        /// Example: 1716212000000L
        /// </param>
        /// <param name="targetDeployment">
        /// The deployment being rolled out
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant2RollingRelease(
            string releaseId,
            double stageIndex,
            global::System.Collections.Generic.IList<global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStage> stages,
            double startedAt,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStatus status,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseAbort? abort,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeployment? baseDeployment,
            double? finishedAt,
            double? promotedByHealthCheckNumber,
            double? promotingAt,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseTargetDeployment? targetDeployment)
        {
            this.Abort = abort;
            this.BaseDeployment = baseDeployment;
            this.FinishedAt = finishedAt;
            this.PromotedByHealthCheckNumber = promotedByHealthCheckNumber;
            this.PromotingAt = promotingAt;
            this.ReleaseId = releaseId ?? throw new global::System.ArgumentNullException(nameof(releaseId));
            this.StageIndex = stageIndex;
            this.Stages = stages ?? throw new global::System.ArgumentNullException(nameof(stages));
            this.StartedAt = startedAt;
            this.Status = status;
            this.TargetDeployment = targetDeployment;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingRelease" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant2RollingRelease()
        {
        }

    }
}