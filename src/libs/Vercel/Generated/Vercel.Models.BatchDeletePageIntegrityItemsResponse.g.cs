
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchDeletePageIntegrityItemsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Failed { get; set; }

        /// <summary>
        /// Index-aligned with the request's items; `error` is set when the item failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("results")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.BatchDeletePageIntegrityItemsResponseResult> Results { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("succeeded")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Succeeded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsResponse" /> class.
        /// </summary>
        /// <param name="failed"></param>
        /// <param name="results">
        /// Index-aligned with the request's items; `error` is set when the item failed.
        /// </param>
        /// <param name="succeeded"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDeletePageIntegrityItemsResponse(
            double failed,
            global::System.Collections.Generic.IList<global::Vercel.BatchDeletePageIntegrityItemsResponseResult> results,
            double succeeded)
        {
            this.Failed = failed;
            this.Results = results ?? throw new global::System.ArgumentNullException(nameof(results));
            this.Succeeded = succeeded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeletePageIntegrityItemsResponse" /> class.
        /// </summary>
        public BatchDeletePageIntegrityItemsResponse()
        {
        }

    }
}