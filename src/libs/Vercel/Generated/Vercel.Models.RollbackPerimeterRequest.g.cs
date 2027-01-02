
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RollbackPerimeterRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceVersion")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SourceVersion { get; set; }

        /// <summary>
        /// A description of the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RollbackPerimeterRequest" /> class.
        /// </summary>
        /// <param name="sourceVersion"></param>
        /// <param name="description">
        /// A description of the change.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RollbackPerimeterRequest(
            int sourceVersion,
            string? description)
        {
            this.SourceVersion = sourceVersion;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RollbackPerimeterRequest" /> class.
        /// </summary>
        public RollbackPerimeterRequest()
        {
        }

    }
}