
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who created the version. Unset on versions created before it was recorded.
    /// </summary>
    public sealed partial class DeleteRedirectsResponseVariant2VersionCreator
    {
        /// <summary>
        /// The ID of the creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The display name of the creator, when available. Only set when listing versions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The type of the creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRedirectsResponseVariant2VersionCreator" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the creator.
        /// </param>
        /// <param name="type">
        /// The type of the creator.
        /// </param>
        /// <param name="name">
        /// The display name of the creator, when available. Only set when listing versions.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteRedirectsResponseVariant2VersionCreator(
            string id,
            string type,
            string? name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRedirectsResponseVariant2VersionCreator" /> class.
        /// </summary>
        public DeleteRedirectsResponseVariant2VersionCreator()
        {
        }

    }
}