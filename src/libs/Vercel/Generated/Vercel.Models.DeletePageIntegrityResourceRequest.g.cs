
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletePageIntegrityResourceRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.DeletePageIntegrityResourceRequestTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.DeletePageIntegrityResourceRequestType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourceUrl")]
        public string? ResourceUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headerName")]
        public string? HeaderName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequest" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceUrl"></param>
        /// <param name="headerName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletePageIntegrityResourceRequest(
            global::Vercel.DeletePageIntegrityResourceRequestType type,
            string? resourceUrl,
            string? headerName)
        {
            this.Type = type;
            this.ResourceUrl = resourceUrl;
            this.HeaderName = headerName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequest" /> class.
        /// </summary>
        public DeletePageIntegrityResourceRequest()
        {
        }

    }
}