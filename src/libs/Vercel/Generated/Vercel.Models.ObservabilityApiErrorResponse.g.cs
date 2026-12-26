
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseError Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("meta")]
        public global::Vercel.ObservabilityApiErrorResponseMeta? Meta { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponse" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="meta"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponse(
            global::Vercel.ObservabilityApiErrorResponseError error,
            global::Vercel.ObservabilityApiErrorResponseMeta? meta)
        {
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.Meta = meta;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponse" /> class.
        /// </summary>
        public ObservabilityApiErrorResponse()
        {
        }

    }
}