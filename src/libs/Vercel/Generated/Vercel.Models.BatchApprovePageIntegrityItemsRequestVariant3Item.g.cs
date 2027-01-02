
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchApprovePageIntegrityItemsRequestVariant3Item
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScopeJsonConverter))]
        public global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope? AllowlistScope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchApprovePageIntegrityItemsRequestVariant3Item" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="allowlistScope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchApprovePageIntegrityItemsRequestVariant3Item(
            string id,
            global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope? allowlistScope)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.AllowlistScope = allowlistScope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchApprovePageIntegrityItemsRequestVariant3Item" /> class.
        /// </summary>
        public BatchApprovePageIntegrityItemsRequestVariant3Item()
        {
        }

    }
}