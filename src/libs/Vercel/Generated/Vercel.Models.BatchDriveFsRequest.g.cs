
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchDriveFsRequest
    {
        /// <summary>
        /// The changes to run in order, up to 50.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ops")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.BatchDriveFsRequestOpVariant1, global::Vercel.BatchDriveFsRequestOpVariant2, global::Vercel.BatchDriveFsRequestOpVariant3, global::Vercel.BatchDriveFsRequestOpVariant4>> Ops { get; set; }

        /// <summary>
        /// Runs the batch only if the drive is at this revision and has no writes that are not flushed when the batch starts.<br/>
        /// Example: flush_abc123
        /// </summary>
        /// <example>flush_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ifRevision")]
        public string? IfRevision { get; set; }

        /// <summary>
        /// Whether to flush the drive after the last op and return its revision.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flush")]
        public bool? Flush { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequest" /> class.
        /// </summary>
        /// <param name="ops">
        /// The changes to run in order, up to 50.
        /// </param>
        /// <param name="ifRevision">
        /// Runs the batch only if the drive is at this revision and has no writes that are not flushed when the batch starts.<br/>
        /// Example: flush_abc123
        /// </param>
        /// <param name="flush">
        /// Whether to flush the drive after the last op and return its revision.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDriveFsRequest(
            global::System.Collections.Generic.IList<global::Vercel.AnyOf<global::Vercel.BatchDriveFsRequestOpVariant1, global::Vercel.BatchDriveFsRequestOpVariant2, global::Vercel.BatchDriveFsRequestOpVariant3, global::Vercel.BatchDriveFsRequestOpVariant4>> ops,
            string? ifRevision,
            bool? flush)
        {
            this.Ops = ops ?? throw new global::System.ArgumentNullException(nameof(ops));
            this.IfRevision = ifRevision;
            this.Flush = flush;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequest" /> class.
        /// </summary>
        public BatchDriveFsRequest()
        {
        }

    }
}