
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Update log headers configuration
    /// </summary>
    public sealed partial class UpdateFirewallConfigRequestVariant16
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateFirewallConfigRequestVariant16ActionJsonConverter))]
        public global::Vercel.UpdateFirewallConfigRequestVariant16Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateFirewallConfigRequestVariant16IdJsonConverter))]
        public global::Vercel.UpdateFirewallConfigRequestVariant16Id? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant1?, global::System.Collections.Generic.IList<string>, global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant3?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant1?, global::System.Collections.Generic.IList<string>, global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant3?> Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateFirewallConfigRequestVariant16" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="action"></param>
        /// <param name="id"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateFirewallConfigRequestVariant16(
            global::Vercel.OneOf<global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant1?, global::System.Collections.Generic.IList<string>, global::Vercel.UpdateFirewallConfigRequestVariant16ValueVariant3?> value,
            global::Vercel.UpdateFirewallConfigRequestVariant16Action action,
            global::Vercel.UpdateFirewallConfigRequestVariant16Id? id)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateFirewallConfigRequestVariant16" /> class.
        /// </summary>
        public UpdateFirewallConfigRequestVariant16()
        {
        }

    }
}