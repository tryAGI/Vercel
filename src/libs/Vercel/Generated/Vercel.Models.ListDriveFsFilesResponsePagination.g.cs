
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListDriveFsFilesResponsePagination
    {
        /// <summary>
        /// Number of entries in the page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        /// Cursor of the next page, or `null` on the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next")]
        public string? Next { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListDriveFsFilesResponsePagination" /> class.
        /// </summary>
        /// <param name="count">
        /// Number of entries in the page.
        /// </param>
        /// <param name="next">
        /// Cursor of the next page, or `null` on the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListDriveFsFilesResponsePagination(
            double count,
            string? next)
        {
            this.Count = count;
            this.Next = next;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListDriveFsFilesResponsePagination" /> class.
        /// </summary>
        public ListDriveFsFilesResponsePagination()
        {
        }

    }
}