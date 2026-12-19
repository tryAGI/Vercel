
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteDriveSnapshotResponse
    {
        /// <summary>
        /// This object contains information related to a Vercel Sandbox Drive Snapshot.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.DriveSnapshot Snapshot { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDriveSnapshotResponse" /> class.
        /// </summary>
        /// <param name="snapshot">
        /// This object contains information related to a Vercel Sandbox Drive Snapshot.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteDriveSnapshotResponse(
            global::Vercel.DriveSnapshot snapshot)
        {
            this.Snapshot = snapshot ?? throw new global::System.ArgumentNullException(nameof(snapshot));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDriveSnapshotResponse" /> class.
        /// </summary>
        public DeleteDriveSnapshotResponse()
        {
        }

    }
}