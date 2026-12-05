
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared4594da7a6f5004ecSandboxSnapshotted
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxSnapshotId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SandboxSnapshotId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workingDirectory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkingDirectory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshottedAt")]
        public double? SnapshottedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecSandboxSnapshotted" /> class.
        /// </summary>
        /// <param name="sandboxSnapshotId"></param>
        /// <param name="workingDirectory"></param>
        /// <param name="snapshottedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared4594da7a6f5004ecSandboxSnapshotted(
            string sandboxSnapshotId,
            string workingDirectory,
            double? snapshottedAt)
        {
            this.SandboxSnapshotId = sandboxSnapshotId ?? throw new global::System.ArgumentNullException(nameof(sandboxSnapshotId));
            this.WorkingDirectory = workingDirectory ?? throw new global::System.ArgumentNullException(nameof(workingDirectory));
            this.SnapshottedAt = snapshottedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecSandboxSnapshotted" /> class.
        /// </summary>
        public AutoSDKShared4594da7a6f5004ecSandboxSnapshotted()
        {
        }

    }
}