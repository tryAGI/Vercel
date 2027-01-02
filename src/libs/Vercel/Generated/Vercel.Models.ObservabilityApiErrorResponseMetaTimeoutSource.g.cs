
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseMetaTimeoutSource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Event { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaTimeoutSourceKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaTimeoutSourceKind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampled")]
        public bool? Sampled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaTimeoutSource" /> class.
        /// </summary>
        /// <param name="event"></param>
        /// <param name="kind"></param>
        /// <param name="sampled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseMetaTimeoutSource(
            string @event,
            global::Vercel.ObservabilityApiErrorResponseMetaTimeoutSourceKind kind,
            bool? sampled)
        {
            this.Event = @event ?? throw new global::System.ArgumentNullException(nameof(@event));
            this.Kind = kind;
            this.Sampled = sampled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaTimeoutSource" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseMetaTimeoutSource()
        {
        }

    }
}