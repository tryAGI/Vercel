
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A connect-src normalization pattern suggestion. Inventory mode returns one best pattern per group (`count &gt;= 2`) with host-scoped `alternatives`. Single-URL mode returns every selectable alternative for `sampleUrl`.
    /// </summary>
    public sealed partial class ListSuggestedConnectSrcPatternsResponseSuggestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alternatives")]
        public global::System.Collections.Generic.IList<global::Vercel.ListSuggestedConnectSrcPatternsResponseSuggestionAlternative>? Alternatives { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apex")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Apex { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("host")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Host { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lossy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Lossy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pathSegmentsWildcarded")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double PathSegmentsWildcarded { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pinnedPath")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PinnedPath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SampleUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subLabelsWildcarded")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SubLabelsWildcarded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedConnectSrcPatternsResponseSuggestion" /> class.
        /// </summary>
        /// <param name="apex"></param>
        /// <param name="count"></param>
        /// <param name="host"></param>
        /// <param name="lossy"></param>
        /// <param name="pathSegmentsWildcarded"></param>
        /// <param name="pattern"></param>
        /// <param name="pinnedPath"></param>
        /// <param name="sampleUrl"></param>
        /// <param name="subLabelsWildcarded"></param>
        /// <param name="alternatives"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSuggestedConnectSrcPatternsResponseSuggestion(
            string apex,
            double count,
            string host,
            bool lossy,
            double pathSegmentsWildcarded,
            string pattern,
            string pinnedPath,
            string sampleUrl,
            double subLabelsWildcarded,
            global::System.Collections.Generic.IList<global::Vercel.ListSuggestedConnectSrcPatternsResponseSuggestionAlternative>? alternatives)
        {
            this.Alternatives = alternatives;
            this.Apex = apex ?? throw new global::System.ArgumentNullException(nameof(apex));
            this.Count = count;
            this.Host = host ?? throw new global::System.ArgumentNullException(nameof(host));
            this.Lossy = lossy;
            this.PathSegmentsWildcarded = pathSegmentsWildcarded;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.PinnedPath = pinnedPath ?? throw new global::System.ArgumentNullException(nameof(pinnedPath));
            this.SampleUrl = sampleUrl ?? throw new global::System.ArgumentNullException(nameof(sampleUrl));
            this.SubLabelsWildcarded = subLabelsWildcarded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedConnectSrcPatternsResponseSuggestion" /> class.
        /// </summary>
        public ListSuggestedConnectSrcPatternsResponseSuggestion()
        {
        }

    }
}