
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FlushDriveFsResponse
    {
        /// <summary>
        /// The revision of the drive after the flush, or `null` when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public string? Revision { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FlushDriveFsResponse" /> class.
        /// </summary>
        /// <param name="revision">
        /// The revision of the drive after the flush, or `null` when it has none.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FlushDriveFsResponse(
            string? revision)
        {
            this.Revision = revision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FlushDriveFsResponse" /> class.
        /// </summary>
        public FlushDriveFsResponse()
        {
        }

    }
}