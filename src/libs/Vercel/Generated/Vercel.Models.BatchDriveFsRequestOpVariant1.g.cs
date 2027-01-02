
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Writes a regular file, replacing a file or symlink at the path and creating missing parents. A new file gets `644` without `mode`, and a replaced file keeps its own.
    /// </summary>
    public sealed partial class BatchDriveFsRequestOpVariant1
    {
        /// <summary>
        /// Writes a file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("op")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchDriveFsRequestOpVariant1OpJsonConverter))]
        public global::Vercel.BatchDriveFsRequestOpVariant1Op Op { get; set; }

        /// <summary>
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// The file content as base64, up to 3670016 bytes once decoded.<br/>
        /// Example: aGVsbG8=
        /// </summary>
        /// <example>aGVsbG8=</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// Permission bits in octal, such as `644` or `0755`.<br/>
        /// Example: 644
        /// </summary>
        /// <example>644</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        public string? Mode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant1" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="content">
        /// The file content as base64, up to 3670016 bytes once decoded.<br/>
        /// Example: aGVsbG8=
        /// </param>
        /// <param name="op">
        /// Writes a file.
        /// </param>
        /// <param name="mode">
        /// Permission bits in octal, such as `644` or `0755`.<br/>
        /// Example: 644
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDriveFsRequestOpVariant1(
            string path,
            string content,
            global::Vercel.BatchDriveFsRequestOpVariant1Op op,
            string? mode)
        {
            this.Op = op;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant1" /> class.
        /// </summary>
        public BatchDriveFsRequestOpVariant1()
        {
        }

    }
}