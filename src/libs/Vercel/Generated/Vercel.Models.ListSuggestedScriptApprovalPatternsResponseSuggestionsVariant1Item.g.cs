
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alreadyApproved")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double AlreadyApproved { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approved")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Approved { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("awaitingContent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double AwaitingContent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eligiblePending")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EligiblePending { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("leftForReview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LeftForReview { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejected")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Rejected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item" /> class.
        /// </summary>
        /// <param name="alreadyApproved"></param>
        /// <param name="approved"></param>
        /// <param name="awaitingContent"></param>
        /// <param name="eligiblePending"></param>
        /// <param name="leftForReview"></param>
        /// <param name="pattern"></param>
        /// <param name="rejected"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item(
            double alreadyApproved,
            double approved,
            double awaitingContent,
            double eligiblePending,
            double leftForReview,
            string pattern,
            double rejected)
        {
            this.AlreadyApproved = alreadyApproved;
            this.Approved = approved;
            this.AwaitingContent = awaitingContent;
            this.EligiblePending = eligiblePending;
            this.LeftForReview = leftForReview;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.Rejected = rejected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item" /> class.
        /// </summary>
        public ListSuggestedScriptApprovalPatternsResponseSuggestionsVariant1Item()
        {
        }

    }
}