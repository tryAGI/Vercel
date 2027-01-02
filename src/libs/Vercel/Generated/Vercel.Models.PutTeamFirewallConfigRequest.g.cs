
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutTeamFirewallConfigRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firewallEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool FirewallEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managedRules")]
        public object? ManagedRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crs")]
        public global::Vercel.PutTeamFirewallConfigRequestCrs? Crs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        public global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRule>? Rules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rulesets")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRuleset>, global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestRulesets2>>))]
        public global::Vercel.AnyOf<global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRuleset>, global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestRulesets2>>? Rulesets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ips")]
        public global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestIp>? Ips { get; set; }

        /// <summary>
        /// Enable BotID Deep Analysis. Deep Analysis requires Pro or Enterprise. Basic BotID is available on all plans.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("botIdEnabled")]
        public bool? BotIdEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logHeaders")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? LogHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequest" /> class.
        /// </summary>
        /// <param name="firewallEnabled"></param>
        /// <param name="managedRules"></param>
        /// <param name="crs"></param>
        /// <param name="rules"></param>
        /// <param name="rulesets"></param>
        /// <param name="ips"></param>
        /// <param name="botIdEnabled">
        /// Enable BotID Deep Analysis. Deep Analysis requires Pro or Enterprise. Basic BotID is available on all plans.
        /// </param>
        /// <param name="logHeaders"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutTeamFirewallConfigRequest(
            bool firewallEnabled,
            object? managedRules,
            global::Vercel.PutTeamFirewallConfigRequestCrs? crs,
            global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRule>? rules,
            global::Vercel.AnyOf<global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestRuleset>, global::System.Collections.Generic.Dictionary<string, global::Vercel.PutTeamFirewallConfigRequestRulesets2>>? rulesets,
            global::System.Collections.Generic.IList<global::Vercel.PutTeamFirewallConfigRequestIp>? ips,
            bool? botIdEnabled,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? logHeaders)
        {
            this.FirewallEnabled = firewallEnabled;
            this.ManagedRules = managedRules;
            this.Crs = crs;
            this.Rules = rules;
            this.Rulesets = rulesets;
            this.Ips = ips;
            this.BotIdEnabled = botIdEnabled;
            this.LogHeaders = logHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequest" /> class.
        /// </summary>
        public PutTeamFirewallConfigRequest()
        {
        }

    }
}