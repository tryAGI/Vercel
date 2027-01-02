
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Toggle bot ID
    /// </summary>
    public sealed partial class UpdateFirewallConfigRequestVariant15
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateFirewallConfigRequestVariant15ActionJsonConverter))]
        public global::Vercel.UpdateFirewallConfigRequestVariant15Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateFirewallConfigRequestVariant15IdJsonConverter))]
        public global::Vercel.UpdateFirewallConfigRequestVariant15Id? Id { get; set; }

        /// <summary>
        /// Set to true for Deep Analysis (requires Pro or Enterprise) or false for Basic BotID (available on all plans).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateFirewallConfigRequestVariant15" /> class.
        /// </summary>
        /// <param name="value">
        /// Set to true for Deep Analysis (requires Pro or Enterprise) or false for Basic BotID (available on all plans).
        /// </param>
        /// <param name="action"></param>
        /// <param name="id"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateFirewallConfigRequestVariant15(
            bool value,
            global::Vercel.UpdateFirewallConfigRequestVariant15Action action,
            global::Vercel.UpdateFirewallConfigRequestVariant15Id? id)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateFirewallConfigRequestVariant15" /> class.
        /// </summary>
        public UpdateFirewallConfigRequestVariant15()
        {
        }

    }
}