
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Present when the release was aborted
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant2RollingReleaseAbort
    {
        /// <summary>
        /// What aborted the release<br/>
        /// Example: HEALTH_CHECK
        /// </summary>
        /// <example>HEALTH_CHECK</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cause")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCauseJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause Cause { get; set; }

        /// <summary>
        /// The health-check run that aborted the release, when `cause` is `HEALTH_CHECK`<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("healthCheckNumber")]
        public double? HealthCheckNumber { get; set; }

        /// <summary>
        /// The 0-based index into `stages` of the stage the release was aborted in<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stageIndex")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StageIndex { get; set; }

        /// <summary>
        /// The user who aborted the release<br/>
        /// Example: usr_abc123
        /// </summary>
        /// <example>usr_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseAbort" /> class.
        /// </summary>
        /// <param name="cause">
        /// What aborted the release<br/>
        /// Example: HEALTH_CHECK
        /// </param>
        /// <param name="stageIndex">
        /// The 0-based index into `stages` of the stage the release was aborted in<br/>
        /// Example: 1
        /// </param>
        /// <param name="healthCheckNumber">
        /// The health-check run that aborted the release, when `cause` is `HEALTH_CHECK`<br/>
        /// Example: 12
        /// </param>
        /// <param name="userId">
        /// The user who aborted the release<br/>
        /// Example: usr_abc123
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant2RollingReleaseAbort(
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause cause,
            double stageIndex,
            double? healthCheckNumber,
            string? userId)
        {
            this.Cause = cause;
            this.HealthCheckNumber = healthCheckNumber;
            this.StageIndex = stageIndex;
            this.UserId = userId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseAbort" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant2RollingReleaseAbort()
        {
        }

    }
}