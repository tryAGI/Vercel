
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutTeamFirewallConfigRequestRuleActionMitigate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutTeamFirewallConfigRequestRuleActionMitigateActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateAction Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRateLimit, string>))]
        public global::Vercel.AnyOf<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRateLimit, string>? RateLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirect")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRedirect, string>))]
        public global::Vercel.AnyOf<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRedirect, string>? Redirect { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actionDuration")]
        public string? ActionDuration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bypassSystem")]
        public bool? BypassSystem { get; set; }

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
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestRuleActionMitigate" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="rateLimit"></param>
        /// <param name="redirect"></param>
        /// <param name="actionDuration"></param>
        /// <param name="bypassSystem"></param>
        /// <param name="logHeaders"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutTeamFirewallConfigRequestRuleActionMitigate(
            global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateAction action,
            global::Vercel.AnyOf<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRateLimit, string>? rateLimit,
            global::Vercel.AnyOf<global::Vercel.PutTeamFirewallConfigRequestRuleActionMitigateRedirect, string>? redirect,
            string? actionDuration,
            bool? bypassSystem,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? logHeaders)
        {
            this.Action = action;
            this.RateLimit = rateLimit;
            this.Redirect = redirect;
            this.ActionDuration = actionDuration;
            this.BypassSystem = bypassSystem;
            this.LogHeaders = logHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestRuleActionMitigate" /> class.
        /// </summary>
        public PutTeamFirewallConfigRequestRuleActionMitigate()
        {
        }

    }
}