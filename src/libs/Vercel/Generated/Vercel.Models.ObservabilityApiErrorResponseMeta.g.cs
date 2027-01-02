
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseMeta
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Outputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.ObservabilityApiErrorResponseMetaSource> Sources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("statistics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaStatistics Statistics { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout")]
        public global::Vercel.ObservabilityApiErrorResponseMetaTimeout? Timeout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMeta" /> class.
        /// </summary>
        /// <param name="outputs"></param>
        /// <param name="sources"></param>
        /// <param name="statistics"></param>
        /// <param name="timeout"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseMeta(
            object outputs,
            global::System.Collections.Generic.IList<global::Vercel.ObservabilityApiErrorResponseMetaSource> sources,
            global::Vercel.ObservabilityApiErrorResponseMetaStatistics statistics,
            global::Vercel.ObservabilityApiErrorResponseMetaTimeout? timeout)
        {
            this.Outputs = outputs ?? throw new global::System.ArgumentNullException(nameof(outputs));
            this.Sources = sources ?? throw new global::System.ArgumentNullException(nameof(sources));
            this.Statistics = statistics ?? throw new global::System.ArgumentNullException(nameof(statistics));
            this.Timeout = timeout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMeta" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseMeta()
        {
        }

    }
}