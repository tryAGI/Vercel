
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSuggestedScriptApprovalPatternsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suggestions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item>, global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item>, global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item>> Suggestions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponse" /> class.
        /// </summary>
        /// <param name="suggestions"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSuggestedScriptApprovalPatternsResponse(
            global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item>, global::System.Collections.Generic.IList<global::Vercel.ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant2Item>> suggestions)
        {
            this.Suggestions = suggestions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponse" /> class.
        /// </summary>
        public ListSuggestedScriptApprovalPatternsResponse()
        {
        }

    }
}