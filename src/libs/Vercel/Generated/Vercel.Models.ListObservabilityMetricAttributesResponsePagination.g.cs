
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Pagination details for this page of results.
    /// </summary>
    public sealed partial class ListObservabilityMetricAttributesResponsePagination
    {
        /// <summary>
        /// Whether more results are available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasMore")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Value of `cursor` for the next page, or null on the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricAttributesResponsePagination" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Whether more results are available.
        /// </param>
        /// <param name="nextCursor">
        /// Value of `cursor` for the next page, or null on the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListObservabilityMetricAttributesResponsePagination(
            bool hasMore,
            string? nextCursor)
        {
            this.HasMore = hasMore;
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListObservabilityMetricAttributesResponsePagination" /> class.
        /// </summary>
        public ListObservabilityMetricAttributesResponsePagination()
        {
        }

    }
}