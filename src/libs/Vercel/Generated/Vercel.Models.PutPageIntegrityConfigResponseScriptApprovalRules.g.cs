
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponseScriptApprovalRules
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reconciliation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesReconciliationItem> Reconciliation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRule> Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRules" /> class.
        /// </summary>
        /// <param name="reconciliation"></param>
        /// <param name="rules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponseScriptApprovalRules(
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesReconciliationItem> reconciliation,
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRulesRule> rules)
        {
            this.Reconciliation = reconciliation ?? throw new global::System.ArgumentNullException(nameof(reconciliation));
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseScriptApprovalRules" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponseScriptApprovalRules()
        {
        }

    }
}