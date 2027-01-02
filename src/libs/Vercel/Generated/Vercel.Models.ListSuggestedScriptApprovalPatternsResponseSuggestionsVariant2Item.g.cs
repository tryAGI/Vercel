
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleUrls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SampleUrls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item" /> class.
        /// </summary>
        /// <param name="count"></param>
        /// <param name="pattern"></param>
        /// <param name="sampleUrls"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item(
            double count,
            string pattern,
            global::System.Collections.Generic.IList<string> sampleUrls)
        {
            this.Count = count;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.SampleUrls = sampleUrls ?? throw new global::System.ArgumentNullException(nameof(sampleUrls));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item" /> class.
        /// </summary>
        public ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item()
        {
        }

    }
}