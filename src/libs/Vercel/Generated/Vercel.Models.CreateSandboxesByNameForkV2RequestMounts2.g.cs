
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateSandboxesByNameForkV2RequestMounts2
    {
        /// <summary>
        /// Name of the drive to mount. The drive must already exist.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("drive")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Drive { get; set; }

        /// <summary>
        /// Named snapshot from the drive to mount as read-only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot")]
        public string? Snapshot { get; set; }

        /// <summary>
        /// Mount the drive as read-write, or as a read-only snapshot. One writer is permitted at a time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateSandboxesByNameForkV2RequestMountsModeJsonConverter))]
        public global::Vercel.CreateSandboxesByNameForkV2RequestMountsMode? Mode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxesByNameForkV2RequestMounts2" /> class.
        /// </summary>
        /// <param name="drive">
        /// Name of the drive to mount. The drive must already exist.
        /// </param>
        /// <param name="snapshot">
        /// Named snapshot from the drive to mount as read-only.
        /// </param>
        /// <param name="mode">
        /// Mount the drive as read-write, or as a read-only snapshot. One writer is permitted at a time.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSandboxesByNameForkV2RequestMounts2(
            string drive,
            string? snapshot,
            global::Vercel.CreateSandboxesByNameForkV2RequestMountsMode? mode)
        {
            this.Drive = drive ?? throw new global::System.ArgumentNullException(nameof(drive));
            this.Snapshot = snapshot;
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxesByNameForkV2RequestMounts2" /> class.
        /// </summary>
        public CreateSandboxesByNameForkV2RequestMounts2()
        {
        }

    }
}