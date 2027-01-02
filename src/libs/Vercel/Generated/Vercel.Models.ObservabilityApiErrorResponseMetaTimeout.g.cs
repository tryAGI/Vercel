
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseMetaTimeout
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string QueryId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaTimeoutSource Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resultKind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaTimeoutResultKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseMetaTimeoutResultKind ResultKind { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaTimeout" /> class.
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="source"></param>
        /// <param name="resultKind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseMetaTimeout(
            string queryId,
            global::Vercel.ObservabilityApiErrorResponseMetaTimeoutSource source,
            global::Vercel.ObservabilityApiErrorResponseMetaTimeoutResultKind resultKind)
        {
            this.QueryId = queryId ?? throw new global::System.ArgumentNullException(nameof(queryId));
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
            this.ResultKind = resultKind;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaTimeout" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseMetaTimeout()
        {
        }

    }
}