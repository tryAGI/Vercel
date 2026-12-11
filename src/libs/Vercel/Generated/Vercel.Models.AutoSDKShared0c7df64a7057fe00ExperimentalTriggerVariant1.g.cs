
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consumer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Consumer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initialDelaySeconds")]
        public double? InitialDelaySeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxConcurrency")]
        public double? MaxConcurrency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxDeliveries")]
        public double? MaxDeliveries { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retryAfterSeconds")]
        public double? RetryAfterSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topic")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Topic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1TypeJsonConverter))]
        public global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1" /> class.
        /// </summary>
        /// <param name="consumer"></param>
        /// <param name="topic"></param>
        /// <param name="initialDelaySeconds"></param>
        /// <param name="maxConcurrency"></param>
        /// <param name="maxDeliveries"></param>
        /// <param name="retryAfterSeconds"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1(
            string consumer,
            string topic,
            double? initialDelaySeconds,
            double? maxConcurrency,
            double? maxDeliveries,
            double? retryAfterSeconds,
            global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type type)
        {
            this.Consumer = consumer ?? throw new global::System.ArgumentNullException(nameof(consumer));
            this.InitialDelaySeconds = initialDelaySeconds;
            this.MaxConcurrency = maxConcurrency;
            this.MaxDeliveries = maxDeliveries;
            this.RetryAfterSeconds = retryAfterSeconds;
            this.Topic = topic ?? throw new global::System.ArgumentNullException(nameof(topic));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1" /> class.
        /// </summary>
        public AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1()
        {
        }

    }
}