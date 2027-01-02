
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RenameDriveFsFileRequest
    {
        /// <summary>
        /// Absolute path to rename, from the root of the drive.<br/>
        /// Example: /data/draft.csv
        /// </summary>
        /// <example>/data/draft.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string From { get; set; }

        /// <summary>
        /// New absolute path, from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string To { get; set; }

        /// <summary>
        /// Renames only if the drive is at this revision and has no writes that are not flushed.<br/>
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
        /// Initializes a new instance of the <see cref="RenameDriveFsFileRequest" /> class.
        /// </summary>
        /// <param name="from">
        /// Absolute path to rename, from the root of the drive.<br/>
        /// Example: /data/draft.csv
        /// </param>
        /// <param name="to">
        /// New absolute path, from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="ifRevision">
        /// Renames only if the drive is at this revision and has no writes that are not flushed.<br/>
        /// Example: flush_abc123
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RenameDriveFsFileRequest(
            string from,
            string to,
            string? ifRevision)
        {
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.To = to ?? throw new global::System.ArgumentNullException(nameof(to));
            this.IfRevision = ifRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RenameDriveFsFileRequest" /> class.
        /// </summary>
        public RenameDriveFsFileRequest()
        {
        }

    }
}