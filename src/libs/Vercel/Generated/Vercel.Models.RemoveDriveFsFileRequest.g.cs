
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RemoveDriveFsFileRequest
    {
        /// <summary>
        /// Absolute path to remove from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Whether to remove a directory with its contents.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recursive")]
        public bool? Recursive { get; set; }

        /// <summary>
        /// Removes the path only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </summary>
        /// <example>flush_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ifRevision")]
        public string? IfRevision { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveDriveFsFileRequest" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path to remove from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="recursive">
        /// Whether to remove a directory with its contents.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="ifRevision">
        /// Removes the path only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RemoveDriveFsFileRequest(
            string path,
            bool? recursive,
            string? ifRevision)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Recursive = recursive;
            this.IfRevision = ifRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveDriveFsFileRequest" /> class.
        /// </summary>
        public RemoveDriveFsFileRequest()
        {
        }

    }
}