
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Every stage before the final 100% stage
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant2RollingReleaseStage
    {
        /// <summary>
        /// The health-check run whose pass advanced the release out of the stage<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("advancedByHealthCheckNumber")]
        public double? AdvancedByHealthCheckNumber { get; set; }

        /// <summary>
        /// The minimum time in milliseconds the release stays in the stage<br/>
        /// Example: 600000
        /// </summary>
        /// <example>600000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DurationMs { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the release left the stage<br/>
        /// Example: 1716211100000L
        /// </summary>
        /// <example>1716211100000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("finishedAt")]
        public double? FinishedAt { get; set; }

        /// <summary>
        /// The stage's health check, or null when the stage advances on its duration alone
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("healthCheck")]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck? HealthCheck { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the release entered the stage<br/>
        /// Example: 1716210500000L
        /// </summary>
        /// <example>1716210500000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startedAt")]
        public double? StartedAt { get; set; }

        /// <summary>
        /// The percentage of traffic served by the target deployment during the stage<br/>
        /// Example: 25
        /// </summary>
        /// <example>25</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetPercentage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double TargetPercentage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseStage" /> class.
        /// </summary>
        /// <param name="durationMs">
        /// The minimum time in milliseconds the release stays in the stage<br/>
        /// Example: 600000
        /// </param>
        /// <param name="targetPercentage">
        /// The percentage of traffic served by the target deployment during the stage<br/>
        /// Example: 25
        /// </param>
        /// <param name="advancedByHealthCheckNumber">
        /// The health-check run whose pass advanced the release out of the stage<br/>
        /// Example: 10
        /// </param>
        /// <param name="finishedAt">
        /// Unix timestamp in milliseconds when the release left the stage<br/>
        /// Example: 1716211100000L
        /// </param>
        /// <param name="healthCheck">
        /// The stage's health check, or null when the stage advances on its duration alone
        /// </param>
        /// <param name="startedAt">
        /// Unix timestamp in milliseconds when the release entered the stage<br/>
        /// Example: 1716210500000L
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant2RollingReleaseStage(
            double durationMs,
            double targetPercentage,
            double? advancedByHealthCheckNumber,
            double? finishedAt,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck? healthCheck,
            double? startedAt)
        {
            this.AdvancedByHealthCheckNumber = advancedByHealthCheckNumber;
            this.DurationMs = durationMs;
            this.FinishedAt = finishedAt;
            this.HealthCheck = healthCheck;
            this.StartedAt = startedAt;
            this.TargetPercentage = targetPercentage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseStage" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant2RollingReleaseStage()
        {
        }

    }
}