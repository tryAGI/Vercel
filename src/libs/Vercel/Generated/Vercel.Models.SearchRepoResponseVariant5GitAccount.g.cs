
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchRepoResponseVariant5GitAccount
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("namespaceId")]
        public string? NamespaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.SearchRepoResponseVariant5GitAccountProviderJsonConverter))]
        public global::Vercel.SearchRepoResponseVariant5GitAccountProvider Provider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchRepoResponseVariant5GitAccount" /> class.
        /// </summary>
        /// <param name="namespaceId"></param>
        /// <param name="provider"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchRepoResponseVariant5GitAccount(
            string? namespaceId,
            global::Vercel.SearchRepoResponseVariant5GitAccountProvider provider)
        {
            this.NamespaceId = namespaceId;
            this.Provider = provider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchRepoResponseVariant5GitAccount" /> class.
        /// </summary>
        public SearchRepoResponseVariant5GitAccount()
        {
        }

    }
}