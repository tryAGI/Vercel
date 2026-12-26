
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator
    {
        /// <summary>
        /// The ID of the actor.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The display name of an app or integration actor, when available. Only set when reading Page Integrity inventory and config.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The type of the actor.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the actor.
        /// </param>
        /// <param name="type">
        /// The type of the actor.
        /// </param>
        /// <param name="name">
        /// The display name of an app or integration actor, when available. Only set when reading Page Integrity inventory and config.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator(
            string id,
            global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType type,
            string? name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator()
        {
        }

    }
}