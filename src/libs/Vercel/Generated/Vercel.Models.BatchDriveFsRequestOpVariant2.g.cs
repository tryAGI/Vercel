
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Removes a file, symlink or directory, never what a symlink points to. A directory that is not empty needs `recursive`.
    /// </summary>
    public sealed partial class BatchDriveFsRequestOpVariant2
    {
        /// <summary>
        /// Removes a path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("op")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchDriveFsRequestOpVariant2OpJsonConverter))]
        public global::Vercel.BatchDriveFsRequestOpVariant2Op Op { get; set; }

        /// <summary>
        /// Absolute path from the root of the drive.<br/>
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant2" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="op">
        /// Removes a path.
        /// </param>
        /// <param name="recursive">
        /// Whether to remove a directory with its contents.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDriveFsRequestOpVariant2(
            string path,
            global::Vercel.BatchDriveFsRequestOpVariant2Op op,
            bool? recursive)
        {
            this.Op = op;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Recursive = recursive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant2" /> class.
        /// </summary>
        public BatchDriveFsRequestOpVariant2()
        {
        }

    }
}