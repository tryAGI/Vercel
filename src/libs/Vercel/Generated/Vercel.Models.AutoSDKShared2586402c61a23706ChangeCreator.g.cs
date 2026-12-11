
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who made the change. Unset on changes recorded without a creator.
    /// </summary>
    public sealed partial class AutoSDKShared2586402c61a23706ChangeCreator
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared2586402c61a23706ChangeCreatorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared2586402c61a23706ChangeCreatorType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="AutoSDKShared2586402c61a23706ChangeCreator" /> class.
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
        public AutoSDKShared2586402c61a23706ChangeCreator(
            string id,
            global::Vercel.AutoSDKShared2586402c61a23706ChangeCreatorType type,
            string? name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared2586402c61a23706ChangeCreator" /> class.
        /// </summary>
        public AutoSDKShared2586402c61a23706ChangeCreator()
        {
        }

    }
}