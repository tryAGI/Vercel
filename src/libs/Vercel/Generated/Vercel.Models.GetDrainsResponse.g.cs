
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDrainsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("drains")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared460dfd8e68d49a58>, global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared99ce5db9addb5a0b>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared460dfd8e68d49a58>, global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared99ce5db9addb5a0b>> Drains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDrainsResponse" /> class.
        /// </summary>
        /// <param name="drains"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDrainsResponse(
            global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared460dfd8e68d49a58>, global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared99ce5db9addb5a0b>> drains)
        {
            this.Drains = drains;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDrainsResponse" /> class.
        /// </summary>
        public GetDrainsResponse()
        {
        }

    }
}