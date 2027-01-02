
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUrlProtectionBypassResponseCustomShareableLink
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authFailCallback")]
        public string? AuthFailCallback { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shareParam")]
        public string? ShareParam { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUrlProtectionBypassResponseCustomShareableLink" /> class.
        /// </summary>
        /// <param name="authFailCallback"></param>
        /// <param name="shareParam"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUrlProtectionBypassResponseCustomShareableLink(
            string? authFailCallback,
            string? shareParam)
        {
            this.AuthFailCallback = authFailCallback;
            this.ShareParam = shareParam;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUrlProtectionBypassResponseCustomShareableLink" /> class.
        /// </summary>
        public GetUrlProtectionBypassResponseCustomShareableLink()
        {
        }

    }
}