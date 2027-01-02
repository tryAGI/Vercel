
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestScriptApprovalRulesRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigRequestScriptApprovalRulesRuleScopeJsonConverter))]
        public global::Vercel.PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope? Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestScriptApprovalRulesRule" /> class.
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="justification"></param>
        /// <param name="scope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestScriptApprovalRulesRule(
            string pattern,
            string justification,
            global::Vercel.PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope? scope)
        {
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestScriptApprovalRulesRule" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestScriptApprovalRulesRule()
        {
        }

    }
}