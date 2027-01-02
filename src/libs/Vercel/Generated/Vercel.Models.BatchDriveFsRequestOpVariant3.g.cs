
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Renames a path as rename(2) does, and creates the missing parents of `to`.
    /// </summary>
    public sealed partial class BatchDriveFsRequestOpVariant3
    {
        /// <summary>
        /// Renames a path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("op")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.BatchDriveFsRequestOpVariant3OpJsonConverter))]
        public global::Vercel.BatchDriveFsRequestOpVariant3Op Op { get; set; }

        /// <summary>
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string From { get; set; }

        /// <summary>
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string To { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant3" /> class.
        /// </summary>
        /// <param name="from">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="to">
        /// Absolute path from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="op">
        /// Renames a path.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDriveFsRequestOpVariant3(
            string from,
            string to,
            global::Vercel.BatchDriveFsRequestOpVariant3Op op)
        {
            this.Op = op;
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.To = to ?? throw new global::System.ArgumentNullException(nameof(to));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDriveFsRequestOpVariant3" /> class.
        /// </summary>
        public BatchDriveFsRequestOpVariant3()
        {
        }

    }
}