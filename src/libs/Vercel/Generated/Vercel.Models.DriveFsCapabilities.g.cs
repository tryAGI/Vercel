
#nullable enable

namespace Vercel
{
    /// <summary>
    /// What the filesystem API supports for a drive at a ref.
    /// </summary>
    public sealed partial class DriveFsCapabilities
    {
        /// <summary>
        /// Largest file size, in bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxFileSize")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MaxFileSize { get; set; }

        /// <summary>
        /// Whether writes are allowed. Only `head` is writable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("writable")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Writable { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveFsCapabilities" /> class.
        /// </summary>
        /// <param name="maxFileSize">
        /// Largest file size, in bytes.
        /// </param>
        /// <param name="writable">
        /// Whether writes are allowed. Only `head` is writable.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DriveFsCapabilities(
            double maxFileSize,
            bool writable)
        {
            this.MaxFileSize = maxFileSize;
            this.Writable = writable;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveFsCapabilities" /> class.
        /// </summary>
        public DriveFsCapabilities()
        {
        }

    }
}