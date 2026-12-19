
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutTeamFirewallConfigRequestManagedRulesVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Active { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutTeamFirewallConfigRequestManagedRulesVariant2ActionJsonConverter))]
        public global::Vercel.PutTeamFirewallConfigRequestManagedRulesVariant2Action? Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleGroups")]
        public global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroups2>? RuleGroups { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestManagedRulesVariant2" /> class.
        /// </summary>
        /// <param name="active"></param>
        /// <param name="action"></param>
        /// <param name="ruleGroups"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutTeamFirewallConfigRequestManagedRulesVariant2(
            bool active,
            global::Vercel.PutTeamFirewallConfigRequestManagedRulesVariant2Action? action,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestManagedRulesVariant2RuleGroups2>? ruleGroups)
        {
            this.Active = active;
            this.Action = action;
            this.RuleGroups = ruleGroups;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestManagedRulesVariant2" /> class.
        /// </summary>
        public PutTeamFirewallConfigRequestManagedRulesVariant2()
        {
        }

    }
}