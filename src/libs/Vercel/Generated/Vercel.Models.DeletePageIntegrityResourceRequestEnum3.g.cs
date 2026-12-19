
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletePageIntegrityResourceRequestEnum3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.DeletePageIntegrityResourceRequestEnumType3JsonConverter))]
        public global::Vercel.DeletePageIntegrityResourceRequestEnumType3 Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourceUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ResourceUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequestEnum3" /> class.
        /// </summary>
        /// <param name="resourceUrl"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletePageIntegrityResourceRequestEnum3(
            string resourceUrl,
            global::Vercel.DeletePageIntegrityResourceRequestEnumType3 type)
        {
            this.Type = type;
            this.ResourceUrl = resourceUrl ?? throw new global::System.ArgumentNullException(nameof(resourceUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequestEnum3" /> class.
        /// </summary>
        public DeletePageIntegrityResourceRequestEnum3()
        {
        }

    }
}