
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchApprovePageIntegrityItemsRequestVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchApprovePageIntegrityItemsRequestVariant3KindJsonConverter))]
        public global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Item> Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchApprovePageIntegrityItemsRequestVariant3ScopeJsonConverter))]
        public global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Scope? Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchApprovePageIntegrityItemsRequestVariant3" /> class.
        /// </summary>
        /// <param name="justification"></param>
        /// <param name="items"></param>
        /// <param name="kind"></param>
        /// <param name="scope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchApprovePageIntegrityItemsRequestVariant3(
            string justification,
            global::System.Collections.Generic.IList<global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Item> items,
            global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Kind kind,
            global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3Scope? scope)
        {
            this.Kind = kind;
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchApprovePageIntegrityItemsRequestVariant3" /> class.
        /// </summary>
        public BatchApprovePageIntegrityItemsRequestVariant3()
        {
        }

    }
}