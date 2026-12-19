
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A sibling pattern on the same host, ranked below the grouped winner.
    /// </summary>
    public sealed partial class ListSuggestedConnectSrcPatternsResponseSuggestionAlternative
    {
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
        [global::System.Text.Json.Serialization.JsonPropertyName("subLabelsWildcarded")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SubLabelsWildcarded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedConnectSrcPatternsResponseSuggestionAlternative" /> class.
        /// </summary>
        /// <param name="apex"></param>
        /// <param name="count"></param>
        /// <param name="host"></param>
        /// <param name="lossy"></param>
        /// <param name="pathSegmentsWildcarded"></param>
        /// <param name="pattern"></param>
        /// <param name="pinnedPath"></param>
        /// <param name="subLabelsWildcarded"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSuggestedConnectSrcPatternsResponseSuggestionAlternative(
            string apex,
            double count,
            string host,
            bool lossy,
            double pathSegmentsWildcarded,
            string pattern,
            string pinnedPath,
            double subLabelsWildcarded)
        {
            this.Apex = apex ?? throw new global::System.ArgumentNullException(nameof(apex));
            this.Count = count;
            this.Host = host ?? throw new global::System.ArgumentNullException(nameof(host));
            this.Lossy = lossy;
            this.PathSegmentsWildcarded = pathSegmentsWildcarded;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.PinnedPath = pinnedPath ?? throw new global::System.ArgumentNullException(nameof(pinnedPath));
            this.SubLabelsWildcarded = subLabelsWildcarded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSuggestedConnectSrcPatternsResponseSuggestionAlternative" /> class.
        /// </summary>
        public ListSuggestedConnectSrcPatternsResponseSuggestionAlternative()
        {
        }

    }
}