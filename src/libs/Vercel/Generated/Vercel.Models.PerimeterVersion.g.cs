
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A committed perimeter version without its configuration.
    /// </summary>
    public sealed partial class PerimeterVersion
    {
        /// <summary>
        /// RFC 3339 timestamp of the version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Present when a user authored the version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        public global::Vercel.PerimeterVersionCreatedBy? CreatedBy { get; set; }

        /// <summary>
        /// A description of the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The perimeter name at this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PerimeterVersionOperationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PerimeterVersionOperation Operation { get; set; }

        /// <summary>
        /// The version whose configuration a rollback restored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceVersion")]
        public double? SourceVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterVersion" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 timestamp of the version.
        /// </param>
        /// <param name="name">
        /// The perimeter name at this version.
        /// </param>
        /// <param name="operation"></param>
        /// <param name="version"></param>
        /// <param name="createdBy">
        /// Present when a user authored the version.
        /// </param>
        /// <param name="description">
        /// A description of the change.
        /// </param>
        /// <param name="sourceVersion">
        /// The version whose configuration a rollback restored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterVersion(
            string createdAt,
            string name,
            global::Vercel.PerimeterVersionOperation operation,
            double version,
            global::Vercel.PerimeterVersionCreatedBy? createdBy,
            string? description,
            double? sourceVersion)
        {
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.CreatedBy = createdBy;
            this.Description = description;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Operation = operation;
            this.SourceVersion = sourceVersion;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterVersion" /> class.
        /// </summary>
        public PerimeterVersion()
        {
        }

    }
}