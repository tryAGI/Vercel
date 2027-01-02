
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchRejectPageIntegrityItemsRequestVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchRejectPageIntegrityItemsRequestVariant3KindJsonConverter))]
        public global::Vercel.BatchRejectPageIntegrityItemsRequestVariant3Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.BatchRejectPageIntegrityItemsRequestVariant3Item> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchRejectPageIntegrityItemsRequestVariant3" /> class.
        /// </summary>
        /// <param name="items"></param>
        /// <param name="kind"></param>
        /// <param name="justification"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchRejectPageIntegrityItemsRequestVariant3(
            global::System.Collections.Generic.IList<global::Vercel.BatchRejectPageIntegrityItemsRequestVariant3Item> items,
            global::Vercel.BatchRejectPageIntegrityItemsRequestVariant3Kind kind,
            string? justification)
        {
            this.Kind = kind;
            this.Justification = justification;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchRejectPageIntegrityItemsRequestVariant3" /> class.
        /// </summary>
        public BatchRejectPageIntegrityItemsRequestVariant3()
        {
        }

    }
}