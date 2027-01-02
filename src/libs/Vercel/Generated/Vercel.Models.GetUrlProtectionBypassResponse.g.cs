
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUrlProtectionBypassResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customShareableLink")]
        public global::Vercel.GetUrlProtectionBypassResponseCustomShareableLink? CustomShareableLink { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protectionBypass")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vercel.GetUrlProtectionBypassResponseProtectionBypass2> ProtectionBypass { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUrlProtectionBypassResponse" /> class.
        /// </summary>
        /// <param name="protectionBypass"></param>
        /// <param name="customShareableLink"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUrlProtectionBypassResponse(
            global::System.Collections.Generic.Dictionary<string, global::Vercel.GetUrlProtectionBypassResponseProtectionBypass2> protectionBypass,
            global::Vercel.GetUrlProtectionBypassResponseCustomShareableLink? customShareableLink)
        {
            this.CustomShareableLink = customShareableLink;
            this.ProtectionBypass = protectionBypass ?? throw new global::System.ArgumentNullException(nameof(protectionBypass));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUrlProtectionBypassResponse" /> class.
        /// </summary>
        public GetUrlProtectionBypassResponse()
        {
        }

    }
}