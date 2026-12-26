
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The stage's health-check runs, newest first
    /// </summary>
    public sealed partial class GetRollingReleaseHealthChecksResponseHealthCheck
    {
        /// <summary>
        /// Failed requests served by the base in the query window<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseErrors")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double BaseErrors { get; set; }

        /// <summary>
        /// Requests served by the base in the query window<br/>
        /// Example: 1000
        /// </summary>
        /// <example>1000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseTotalRequests")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double BaseTotalRequests { get; set; }

        /// <summary>
        /// Failed requests served by the canary in the query window<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("canaryErrors")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CanaryErrors { get; set; }

        /// <summary>
        /// Requests served by the canary in the query window<br/>
        /// Example: 50
        /// </summary>
        /// <example>50</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("canaryTotalRequests")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CanaryTotalRequests { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds when the run was recorded<br/>
        /// Example: 1716210565000L
        /// </summary>
        /// <example>1716210565000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CheckedAt { get; set; }

        /// <summary>
        /// What the run led the release to do<br/>
        /// Example: CONTINUE
        /// </summary>
        /// <example>CONTINUE</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseHealthChecksResponseHealthCheckDecisionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckDecision Decision { get; set; }

        /// <summary>
        /// The run's number, increasing across the whole release<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("healthCheckNumber")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double HealthCheckNumber { get; set; }

        /// <summary>
        /// Why the run was inconclusive<br/>
        /// Example: NO_TRAFFIC
        /// </summary>
        /// <example>NO_TRAFFIC</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inconclusiveReason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReasonJsonConverter))]
        public global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason? InconclusiveReason { get; set; }

        /// <summary>
        /// The one-sided Fisher exact test p-value, omitted when the canary was no worse than the base or the run was inconclusive<br/>
        /// Example: 0.4F
        /// </summary>
        /// <example>0.4F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pValue")]
        public double? PValue { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds of the end of the query window<br/>
        /// Example: 1716210560000L
        /// </summary>
        /// <example>1716210560000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryEndAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double QueryEndAt { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds of the start of the query window<br/>
        /// Example: 1716210500000L
        /// </summary>
        /// <example>1716210500000L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryStartAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double QueryStartAt { get; set; }

        /// <summary>
        /// The run's outcome<br/>
        /// Example: PASS
        /// </summary>
        /// <example>PASS</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("result")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetRollingReleaseHealthChecksResponseHealthCheckResultJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckResult Result { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseHealthChecksResponseHealthCheck" /> class.
        /// </summary>
        /// <param name="baseErrors">
        /// Failed requests served by the base in the query window<br/>
        /// Example: 10
        /// </param>
        /// <param name="baseTotalRequests">
        /// Requests served by the base in the query window<br/>
        /// Example: 1000
        /// </param>
        /// <param name="canaryErrors">
        /// Failed requests served by the canary in the query window<br/>
        /// Example: 1
        /// </param>
        /// <param name="canaryTotalRequests">
        /// Requests served by the canary in the query window<br/>
        /// Example: 50
        /// </param>
        /// <param name="checkedAt">
        /// Unix timestamp in milliseconds when the run was recorded<br/>
        /// Example: 1716210565000L
        /// </param>
        /// <param name="decision">
        /// What the run led the release to do<br/>
        /// Example: CONTINUE
        /// </param>
        /// <param name="healthCheckNumber">
        /// The run's number, increasing across the whole release<br/>
        /// Example: 12
        /// </param>
        /// <param name="queryEndAt">
        /// Unix timestamp in milliseconds of the end of the query window<br/>
        /// Example: 1716210560000L
        /// </param>
        /// <param name="queryStartAt">
        /// Unix timestamp in milliseconds of the start of the query window<br/>
        /// Example: 1716210500000L
        /// </param>
        /// <param name="result">
        /// The run's outcome<br/>
        /// Example: PASS
        /// </param>
        /// <param name="inconclusiveReason">
        /// Why the run was inconclusive<br/>
        /// Example: NO_TRAFFIC
        /// </param>
        /// <param name="pValue">
        /// The one-sided Fisher exact test p-value, omitted when the canary was no worse than the base or the run was inconclusive<br/>
        /// Example: 0.4F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRollingReleaseHealthChecksResponseHealthCheck(
            double baseErrors,
            double baseTotalRequests,
            double canaryErrors,
            double canaryTotalRequests,
            double checkedAt,
            global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckDecision decision,
            double healthCheckNumber,
            double queryEndAt,
            double queryStartAt,
            global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckResult result,
            global::Vercel.GetRollingReleaseHealthChecksResponseHealthCheckInconclusiveReason? inconclusiveReason,
            double? pValue)
        {
            this.BaseErrors = baseErrors;
            this.BaseTotalRequests = baseTotalRequests;
            this.CanaryErrors = canaryErrors;
            this.CanaryTotalRequests = canaryTotalRequests;
            this.CheckedAt = checkedAt;
            this.Decision = decision;
            this.HealthCheckNumber = healthCheckNumber;
            this.InconclusiveReason = inconclusiveReason;
            this.PValue = pValue;
            this.QueryEndAt = queryEndAt;
            this.QueryStartAt = queryStartAt;
            this.Result = result;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRollingReleaseHealthChecksResponseHealthCheck" /> class.
        /// </summary>
        public GetRollingReleaseHealthChecksResponseHealthCheck()
        {
        }

    }
}