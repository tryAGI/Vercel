
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Groups observations into calendar intervals in a specified time zone. Incompatible with `bucketSeconds` and `per: "second"`.
    /// </summary>
    public sealed partial class QueryObservabilityMetricsRequestCalendarBucket
    {
        /// <summary>
        /// Calendar unit that defines the bucket boundaries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.QueryObservabilityMetricsRequestCalendarBucketUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.QueryObservabilityMetricsRequestCalendarBucketUnit Unit { get; set; }

        /// <summary>
        /// Number of calendar units per bucket. Maximum: 366 days, 52 weeks, 12 months or 1 year.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        /// IANA time zone that determines local bucket boundaries.<br/>
        /// Example: America/New_York
        /// </summary>
        /// <example>America/New_York</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Timezone { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestCalendarBucket" /> class.
        /// </summary>
        /// <param name="unit">
        /// Calendar unit that defines the bucket boundaries.
        /// </param>
        /// <param name="count">
        /// Number of calendar units per bucket. Maximum: 366 days, 52 weeks, 12 months or 1 year.
        /// </param>
        /// <param name="timezone">
        /// IANA time zone that determines local bucket boundaries.<br/>
        /// Example: America/New_York
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricsRequestCalendarBucket(
            global::Vercel.QueryObservabilityMetricsRequestCalendarBucketUnit unit,
            double count,
            string timezone)
        {
            this.Unit = unit;
            this.Count = count;
            this.Timezone = timezone ?? throw new global::System.ArgumentNullException(nameof(timezone));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricsRequestCalendarBucket" /> class.
        /// </summary>
        public QueryObservabilityMetricsRequestCalendarBucket()
        {
        }

    }
}