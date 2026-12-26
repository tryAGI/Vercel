
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateObservabilityMetricMetadataRequest
    {
        /// <summary>
        /// Explanation of what the metric measures. Omitting this field clears the stored description. Text must contain 1–500 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Unit used to display metric values. Changing the unit does not convert existing observations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateObservabilityMetricMetadataRequestUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.UpdateObservabilityMetricMetadataRequestUnit Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateObservabilityMetricMetadataRequest" /> class.
        /// </summary>
        /// <param name="unit">
        /// Unit used to display metric values. Changing the unit does not convert existing observations.
        /// </param>
        /// <param name="description">
        /// Explanation of what the metric measures. Omitting this field clears the stored description. Text must contain 1–500 characters after trimming.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateObservabilityMetricMetadataRequest(
            global::Vercel.UpdateObservabilityMetricMetadataRequestUnit unit,
            string? description)
        {
            this.Description = description;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateObservabilityMetricMetadataRequest" /> class.
        /// </summary>
        public UpdateObservabilityMetricMetadataRequest()
        {
        }

    }
}