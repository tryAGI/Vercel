
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetPageIntegrityScriptSrcPreviewResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedConnectSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedConnectSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedConnectSrcPreview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedConnectSrcPreview { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedScriptSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedScriptSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedScriptSrcPreview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedScriptSrcPreview { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityScriptSrcPreviewResponse" /> class.
        /// </summary>
        /// <param name="computedConnectSrc"></param>
        /// <param name="computedConnectSrcPreview"></param>
        /// <param name="computedScriptSrc"></param>
        /// <param name="computedScriptSrcPreview"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityScriptSrcPreviewResponse(
            string computedConnectSrc,
            string computedConnectSrcPreview,
            string computedScriptSrc,
            string computedScriptSrcPreview)
        {
            this.ComputedConnectSrc = computedConnectSrc ?? throw new global::System.ArgumentNullException(nameof(computedConnectSrc));
            this.ComputedConnectSrcPreview = computedConnectSrcPreview ?? throw new global::System.ArgumentNullException(nameof(computedConnectSrcPreview));
            this.ComputedScriptSrc = computedScriptSrc ?? throw new global::System.ArgumentNullException(nameof(computedScriptSrc));
            this.ComputedScriptSrcPreview = computedScriptSrcPreview ?? throw new global::System.ArgumentNullException(nameof(computedScriptSrcPreview));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityScriptSrcPreviewResponse" /> class.
        /// </summary>
        public GetPageIntegrityScriptSrcPreviewResponse()
        {
        }

    }
}