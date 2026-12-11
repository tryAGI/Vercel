
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Perimeter identity and version metadata.
    /// </summary>
    public sealed partial class PerimeterMetadata
    {
        /// <summary>
        /// RFC 3339 timestamp of the current version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Example: pmtr_a1b2c3d4e5f6g7h8i9j0k1l2m3n4
        /// </summary>
        /// <example>pmtr_a1b2c3d4e5f6g7h8i9j0k1l2m3n4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Example: payments-prod
        /// </summary>
        /// <example>payments-prod</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        /// The current version. Every configuration change creates a new version.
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
        /// Initializes a new instance of the <see cref="PerimeterMetadata" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 timestamp of the current version.
        /// </param>
        /// <param name="id">
        /// Example: pmtr_a1b2c3d4e5f6g7h8i9j0k1l2m3n4
        /// </param>
        /// <param name="name">
        /// Example: payments-prod
        /// </param>
        /// <param name="ownerId"></param>
        /// <param name="version">
        /// The current version. Every configuration change creates a new version.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterMetadata(
            string createdAt,
            string id,
            string name,
            string ownerId,
            double version)
        {
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterMetadata" /> class.
        /// </summary>
        public PerimeterMetadata()
        {
        }

    }
}