
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ClearPageIntegrityInventoryResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cleared")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ClearPageIntegrityInventoryResponseCleared Cleared { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ClearPageIntegrityInventoryResponseDeleted Deleted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deletedCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DeletedCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClearPageIntegrityInventoryResponse" /> class.
        /// </summary>
        /// <param name="cleared"></param>
        /// <param name="deleted"></param>
        /// <param name="deletedCount"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClearPageIntegrityInventoryResponse(
            global::Vercel.ClearPageIntegrityInventoryResponseCleared cleared,
            global::Vercel.ClearPageIntegrityInventoryResponseDeleted deleted,
            double deletedCount)
        {
            this.Cleared = cleared ?? throw new global::System.ArgumentNullException(nameof(cleared));
            this.Deleted = deleted ?? throw new global::System.ArgumentNullException(nameof(deleted));
            this.DeletedCount = deletedCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClearPageIntegrityInventoryResponse" /> class.
        /// </summary>
        public ClearPageIntegrityInventoryResponse()
        {
        }

    }
}