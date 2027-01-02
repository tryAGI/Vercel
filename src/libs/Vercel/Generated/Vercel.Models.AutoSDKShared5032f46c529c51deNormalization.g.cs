
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Provenance recorded on a ConnectSrc row describing the normalization that produced its stored (canonical) URL. Absent on rows written before normalization shipped or while the rollout flag is off; treat absent as "not normalized".
    /// </summary>
    public sealed partial class AutoSDKShared5032f46c529c51deNormalization
    {
        /// <summary>
        /// Host of the domain rule applied, or null if only the generic sanitizer ran.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("appliedDomain")]
        public string? AppliedDomain { get; set; }

        /// <summary>
        /// Justification of the applied rule (for display in the UI / export reports), or null when no domain rule applied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        /// True when the stored URL differs from the observed URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalized")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Normalized { get; set; }

        /// <summary>
        /// Path-pattern of the applied user rule (its `pathPattern`), or null for a default rule / no rule. With `appliedDomain` + `ruleSource` this identifies the rule that owns the row, so a collapsed row can be found and deleted when its rule is removed. Absent on rows written before this shipped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pathPattern")]
        public string? PathPattern { get; set; }

        /// <summary>
        /// Source of the applied domain rule, or null when no domain rule matched.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleSource")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deNormalizationRuleSourceJsonConverter))]
        public global::Vercel.AutoSDKShared5032f46c529c51deNormalizationRuleSource? RuleSource { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared5032f46c529c51deNormalization" /> class.
        /// </summary>
        /// <param name="normalized">
        /// True when the stored URL differs from the observed URL.
        /// </param>
        /// <param name="appliedDomain">
        /// Host of the domain rule applied, or null if only the generic sanitizer ran.
        /// </param>
        /// <param name="justification">
        /// Justification of the applied rule (for display in the UI / export reports), or null when no domain rule applied.
        /// </param>
        /// <param name="pathPattern">
        /// Path-pattern of the applied user rule (its `pathPattern`), or null for a default rule / no rule. With `appliedDomain` + `ruleSource` this identifies the rule that owns the row, so a collapsed row can be found and deleted when its rule is removed. Absent on rows written before this shipped.
        /// </param>
        /// <param name="ruleSource">
        /// Source of the applied domain rule, or null when no domain rule matched.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared5032f46c529c51deNormalization(
            bool normalized,
            string? appliedDomain,
            string? justification,
            string? pathPattern,
            global::Vercel.AutoSDKShared5032f46c529c51deNormalizationRuleSource? ruleSource)
        {
            this.AppliedDomain = appliedDomain;
            this.Justification = justification;
            this.Normalized = normalized;
            this.PathPattern = pathPattern;
            this.RuleSource = ruleSource;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared5032f46c529c51deNormalization" /> class.
        /// </summary>
        public AutoSDKShared5032f46c529c51deNormalization()
        {
        }

    }
}