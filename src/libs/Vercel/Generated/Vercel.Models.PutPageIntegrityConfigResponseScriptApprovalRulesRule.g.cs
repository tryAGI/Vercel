
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponseScriptApprovalRulesRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvedRowCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ApprovedRowCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator Creator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reconciliationStatus")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ReconciliationStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigResponseScriptApprovalRulesRuleScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRulesRule" /> class.
        /// </summary>
        /// <param name="approvedRowCount"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="creator"></param>
        /// <param name="justification"></param>
        /// <param name="pattern"></param>
        /// <param name="reconciliationStatus"></param>
        /// <param name="scope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponseScriptApprovalRulesRule(
            double approvedRowCount,
            double createdAt,
            string createdBy,
            global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreator creator,
            string justification,
            string pattern,
            string reconciliationStatus,
            global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope scope)
        {
            this.ApprovedRowCount = approvedRowCount;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy ?? throw new global::System.ArgumentNullException(nameof(createdBy));
            this.Creator = creator ?? throw new global::System.ArgumentNullException(nameof(creator));
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.ReconciliationStatus = reconciliationStatus ?? throw new global::System.ArgumentNullException(nameof(reconciliationStatus));
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRulesRule" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponseScriptApprovalRulesRule()
        {
        }

    }
}