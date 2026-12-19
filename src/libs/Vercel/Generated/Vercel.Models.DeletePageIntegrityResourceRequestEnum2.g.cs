
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletePageIntegrityResourceRequestEnum2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.DeletePageIntegrityResourceRequestEnumType2JsonConverter))]
        public global::Vercel.DeletePageIntegrityResourceRequestEnumType2 Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headerName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HeaderName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequestEnum2" /> class.
        /// </summary>
        /// <param name="headerName"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletePageIntegrityResourceRequestEnum2(
            string headerName,
            global::Vercel.DeletePageIntegrityResourceRequestEnumType2 type)
        {
            this.Type = type;
            this.HeaderName = headerName ?? throw new global::System.ArgumentNullException(nameof(headerName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceRequestEnum2" /> class.
        /// </summary>
        public DeletePageIntegrityResourceRequestEnum2()
        {
        }

    }
}