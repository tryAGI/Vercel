
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Index-aligned with the request's items; `error` is set when the item failed.
    /// </summary>
    public sealed partial class BatchDeletePageIntegrityItemsResponseResult
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::Vercel.BatchDeletePageIntegrityItemsResponseResultError? Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsResponseResult" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="error"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDeletePageIntegrityItemsResponseResult(
            string id,
            global::Vercel.BatchDeletePageIntegrityItemsResponseResultError? error)
        {
            this.Error = error;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsResponseResult" /> class.
        /// </summary>
        public BatchDeletePageIntegrityItemsResponseResult()
        {
        }

    }
}