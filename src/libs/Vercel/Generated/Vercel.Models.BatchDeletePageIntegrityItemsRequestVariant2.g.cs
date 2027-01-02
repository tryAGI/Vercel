
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchDeletePageIntegrityItemsRequestVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchDeletePageIntegrityItemsRequestVariant2KindJsonConverter))]
        public global::Vercel.BatchDeletePageIntegrityItemsRequestVariant2Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.BatchDeletePageIntegrityItemsRequestVariant2Item> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsRequestVariant2" /> class.
        /// </summary>
        /// <param name="items"></param>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDeletePageIntegrityItemsRequestVariant2(
            global::System.Collections.Generic.IList<global::Vercel.BatchDeletePageIntegrityItemsRequestVariant2Item> items,
            global::Vercel.BatchDeletePageIntegrityItemsRequestVariant2Kind kind)
        {
            this.Kind = kind;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsRequestVariant2" /> class.
        /// </summary>
        public BatchDeletePageIntegrityItemsRequestVariant2()
        {
        }

    }
}