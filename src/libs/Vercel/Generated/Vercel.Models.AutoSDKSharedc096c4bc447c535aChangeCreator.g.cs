
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who made the change. Unset on changes recorded without a creator.
    /// </summary>
    public sealed partial class AutoSDKSharedc096c4bc447c535aChangeCreator
    {
        /// <summary>
        /// The principal's ID; for an integration, its configuration ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedc096c4bc447c535aChangeCreatorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedc096c4bc447c535aChangeCreatorType Type { get; set; }

        /// <summary>
        /// The display name of an app or integration creator, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc096c4bc447c535aChangeCreator" /> class.
        /// </summary>
        /// <param name="id">
        /// The principal's ID; for an integration, its configuration ID.
        /// </param>
        /// <param name="type"></param>
        /// <param name="name">
        /// The display name of an app or integration creator, when available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc096c4bc447c535aChangeCreator(
            string id,
            global::Vercel.AutoSDKSharedc096c4bc447c535aChangeCreatorType type,
            string? name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc096c4bc447c535aChangeCreator" /> class.
        /// </summary>
        public AutoSDKSharedc096c4bc447c535aChangeCreator()
        {
        }

    }
}