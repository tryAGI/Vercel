
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Creates a directory with `mode`, or `755`. With `parents`, missing parents are created and a directory already at the path is kept.
    /// </summary>
    public sealed partial class BatchDriveFsRequestOpVariant4
    {
        /// <summary>
        /// Creates a directory.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("op")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchDriveFsRequestOpVariant4OpJsonConverter))]
        public global::Vercel.BatchDriveFsRequestOpVariant4Op Op { get; set; }

        /// <summary>
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Whether to create missing parents.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parents")]
        public bool? Parents { get; set; }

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
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant4" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="op">
        /// Creates a directory.
        /// </param>
        /// <param name="parents">
        /// Whether to create missing parents.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mode">
        /// Permission bits in octal, such as `644` or `0755`.<br/>
        /// Example: 644
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDriveFsRequestOpVariant4(
            string path,
            global::Vercel.BatchDriveFsRequestOpVariant4Op op,
            bool? parents,
            string? mode)
        {
            this.Op = op;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Parents = parents;
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant4" /> class.
        /// </summary>
        public BatchDriveFsRequestOpVariant4()
        {
        }

    }
}