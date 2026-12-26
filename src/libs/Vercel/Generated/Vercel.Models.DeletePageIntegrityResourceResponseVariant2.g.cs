
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletePageIntegrityResourceResponseVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headerName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HeaderName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.DeletePageIntegrityResourceResponseVariant2TypeJsonConverter))]
        public global::Vercel.DeletePageIntegrityResourceResponseVariant2Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceResponseVariant2" /> class.
        /// </summary>
        /// <param name="headerName"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletePageIntegrityResourceResponseVariant2(
            string headerName,
            global::Vercel.DeletePageIntegrityResourceResponseVariant2Type type)
        {
            this.HeaderName = headerName ?? throw new global::System.ArgumentNullException(nameof(headerName));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePageIntegrityResourceResponseVariant2" /> class.
        /// </summary>
        public DeletePageIntegrityResourceResponseVariant2()
        {
        }

    }
}