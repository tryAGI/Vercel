
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The stage's health check, or null when the stage advances on its duration alone
    /// </summary>
    public sealed partial class GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck
    {
        /// <summary>
        /// Request paths, matched exactly without the query string, dropped from both counts<br/>
        /// Example: [/api/health]
        /// </summary>
        /// <example>[/api/health]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("excludePaths")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ExcludePaths { get; set; }

        /// <summary>
        /// Response statuses dropped from both the error and the total count<br/>
        /// Example: [503]
        /// </summary>
        /// <example>[503]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("excludeStatusCodes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> ExcludeStatusCodes { get; set; }

        /// <summary>
        /// Failing runs within the window that abort the release<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("failureThreshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FailureThreshold { get; set; }

        /// <summary>
        /// A run fails only when the canary is worse and its one-sided Fisher p-value is below this<br/>
        /// Example: 0.05F
        /// </summary>
        /// <example>0.05F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("significanceLevel")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SignificanceLevel { get; set; }

        /// <summary>
        /// What the check compares between the canary and the base<br/>
        /// Example: error-rate-5xx
        /// </summary>
        /// <example>error-rate-5xx</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckTypeJsonConverter))]
        public global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType Type { get; set; }

        /// <summary>
        /// The most recent conclusive runs the failure threshold is counted against<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("windowSize")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double WindowSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck" /> class.
        /// </summary>
        /// <param name="excludePaths">
        /// Request paths, matched exactly without the query string, dropped from both counts<br/>
        /// Example: [/api/health]
        /// </param>
        /// <param name="excludeStatusCodes">
        /// Response statuses dropped from both the error and the total count<br/>
        /// Example: [503]
        /// </param>
        /// <param name="failureThreshold">
        /// Failing runs within the window that abort the release<br/>
        /// Example: 3
        /// </param>
        /// <param name="significanceLevel">
        /// A run fails only when the canary is worse and its one-sided Fisher p-value is below this<br/>
        /// Example: 0.05F
        /// </param>
        /// <param name="windowSize">
        /// The most recent conclusive runs the failure threshold is counted against<br/>
        /// Example: 5
        /// </param>
        /// <param name="type">
        /// What the check compares between the canary and the base<br/>
        /// Example: error-rate-5xx
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck(
            global::System.Collections.Generic.IList<string> excludePaths,
            global::System.Collections.Generic.IList<double> excludeStatusCodes,
            double failureThreshold,
            double significanceLevel,
            double windowSize,
            global::Vercel.GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType type)
        {
            this.ExcludePaths = excludePaths ?? throw new global::System.ArgumentNullException(nameof(excludePaths));
            this.ExcludeStatusCodes = excludeStatusCodes ?? throw new global::System.ArgumentNullException(nameof(excludeStatusCodes));
            this.FailureThreshold = failureThreshold;
            this.SignificanceLevel = significanceLevel;
            this.Type = type;
            this.WindowSize = windowSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck" /> class.
        /// </summary>
        public GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheck()
        {
        }

    }
}